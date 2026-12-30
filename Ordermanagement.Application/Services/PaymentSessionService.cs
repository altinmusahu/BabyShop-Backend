using System.Globalization;
using System.Text.RegularExpressions;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

/// <summary>
/// Two rules keep payments safe: the amount comes from the order in the database, never from the browser; and an order is paid only
/// when Payrexx's API says so. A webhook or the customer coming back only means "go and ask Payrexx"
/// </summary>
public partial class PaymentSessionService(IPaymentRepository repository, IOrderEmailRepository emailRepository, IPayrexxClient payrexx,
    IOptions<ShopSettings> shopOptions, ILogger<PaymentSessionService> logger) : IPaymentSessionService
{
    /// <summary>
    /// Minutes before an unused payment page closes
    /// </summary>
    private const int PageValidity = 60;

    private const int MaxBrandLength = 32;

    private enum PaymentOutcome
    {
        Paid,
        Pending,
        Failed,
        None
    }

    /// <param name="Payrexx">What Payrexx's page offers, null for every method of the account</param>
    /// <param name="Method">How the payment is stored</param>
    private sealed record ShopMethod(string[]? Payrexx, PaymentMethod Method);

    /// <param name="Gateway">Null if Payrexx does not have it, or if it does not belong to this payment</param>
    /// <param name="Settled">What to record, null if it is not paid</param>
    /// <param name="Error">Payrexx could not be asked</param>
    private sealed record PaymentCheck(Payment Payment, PaymentOutcome Outcome, PayrexxGateway? Gateway = null, PaymentStatus? Settled = null,
        PaymentProviderException? Error = null);

    // "Any" is sent when a customer pays again after a failure
    private static readonly Dictionary<string, ShopMethod> Methods = new()
    {
        ["Twint"] = new ShopMethod(["twint"], PaymentMethod.Twint),
        ["ApplePay"] = new ShopMethod(["apple-pay"], PaymentMethod.Card),
        ["Card"] = new ShopMethod(["visa", "mastercard", "american-express"], PaymentMethod.Card),
        ["PostFinance"] = new ShopMethod(["post-finance-pay"], PaymentMethod.PostFinance),
        ["Any"] = new ShopMethod(null, PaymentMethod.Card)
    };

    ///<inheritdoc />
    public async Task<PaymentSessionResponseDto> StartSession(Guid orderId, StartPaymentSessionRequestDto requestDto,
        CancellationToken cancellationToken)
    {
        var (page, language) = ReadReturnUrl(requestDto.ReturnUrl, orderId);

        if (requestDto.Method is null || !Methods.TryGetValue(requestDto.Method, out var method))
            throw new UnprocessableException("This payment method is not available online.");

        var order = await repository.GetOrderWithPayments(orderId, cancellationToken) ?? throw new NotFoundException(nameof(Order), orderId);

        if (order.IsPaid)
            return Paid();

        // The customer may have paid on an earlier page that we did not hear about yet
        var checks = payrexx.IsConfigured ? await CheckAndRecord(order, false, cancellationToken) : [];

        if (Summarize(checks) == PaymentOutcome.Paid)
            return Paid();

        if (order.Status == OrderStatus.Cancelled)
            throw new ConflictException("A cancelled order cannot be paid.");

        if (order.AmountDue <= 0)
            throw new ConflictException("There is nothing to pay for this order.");

        if (!payrexx.IsConfigured)
            throw new NotConfiguredException("Online payment is not available at the moment.");

        ThrowIfNotChecked(checks);

        if (await CloseEarlierPages(order, checks, cancellationToken))
            return Paid();

        var gateway = await payrexx.CreateGateway(ToGateway(order, page, language, method), cancellationToken);

        // Stored before the customer leaves: without it, their payment could not be found again
        var isStored = await repository.ChangeOrder(orderId, current =>
        {
            // Another request may have been faster
            if (current.IsPaid || current.Payments.Any(p => p is { Provider: PaymentProvider.Payrexx, Status: PaymentStatus.Pending }))
                return Task.FromResult(false);

            current.Payments.Add(Payment.Create(orderId, PaymentProvider.Payrexx, method.Method, order.AmountDue, order.Currency,
                gateway.Id.ToString(CultureInfo.InvariantCulture)));

            return Task.FromResult(true);
        }, cancellationToken);

        if (isStored)
            return new PaymentSessionResponseDto("redirect", gateway.Link);

        return await UseConcurrentPage(orderId, gateway, cancellationToken);
    }

    ///<inheritdoc />
    public async Task<PaymentSessionStatusResponseDto> GetStatus(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await repository.GetOrderWithPayments(orderId, cancellationToken) ?? throw new NotFoundException(nameof(Order), orderId);

        if (order.IsPaid)
            return ToDto(PaymentOutcome.Paid);

        if (!payrexx.IsConfigured)
            return ToDto(Summarize(order.Payments.Where(p => p.IsPayrexx).Select(FromDatabase).ToList()));

        var checks = await CheckAndRecord(order, true, cancellationToken);
        var outcome = Summarize(checks);

        if (outcome != PaymentOutcome.Paid)
            ThrowIfNotChecked(checks);

        return ToDto(outcome);
    }

    ///<inheritdoc />
    public async Task HandleNotification(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await repository.GetOrderWithPayments(orderId, cancellationToken);

        // Payments made elsewhere in the same Payrexx account
        if (order is null)
            return;

        if (!payrexx.IsConfigured)
            throw new NotConfiguredException("Payrexx is not configured.");

        ThrowIfNotChecked(await CheckAndRecord(order, false, cancellationToken));
    }

    private static PaymentSessionResponseDto Paid() => new("paid", null);

    private static PaymentSessionStatusResponseDto ToDto(PaymentOutcome outcome) => new(outcome.ToString().ToLowerInvariant());

    private static PaymentCheck FromDatabase(Payment payment)
        => new(payment, payment.IsSettled ? PaymentOutcome.Paid
            : payment.Status is PaymentStatus.Cancelled or PaymentStatus.Failed ? PaymentOutcome.Failed
            : PaymentOutcome.Pending);

    private static PaymentOutcome Summarize(IReadOnlyCollection<PaymentCheck> checks)
        => checks.Count == 0 ? PaymentOutcome.None : checks.Min(check => check.Outcome);

    /// <summary>
    /// If Payrexx could not be asked about one of the payments, we do not know enough to say "not paid"
    /// </summary>
    private static void ThrowIfNotChecked(IEnumerable<PaymentCheck> checks)
    {
        if (checks.FirstOrDefault(check => check.Error is not null)?.Error is { } error)
            throw error;
    }

    /// <summary>
    /// Asks Payrexx about every payment of the order, also replaced ones, and records what it confirmed
    /// </summary>
    private async Task<List<PaymentCheck>> CheckAndRecord(Order order, bool allowCached, CancellationToken cancellationToken)
    {
        var checks = await Task.WhenAll(order.Payments.Where(p => p.IsPayrexx).Select(p => Check(order, p, allowCached, cancellationToken)));

        foreach (var check in checks)
        {
            if (check.Settled is not null && check.Settled != check.Payment.Status)
                await Record(order.Id, check, cancellationToken);
        }

        return [.. checks];
    }

    private async Task<PaymentCheck> Check(Order order, Payment payment, bool allowCached, CancellationToken cancellationToken)
    {
        if (payment.PayrexxGatewayId is not { } gatewayId)
            return FromDatabase(payment) with { Outcome = PaymentOutcome.Failed };

        PayrexxGateway? gateway;

        try
        {
            gateway = await payrexx.GetGateway(gatewayId, allowCached, cancellationToken);
        }
        catch (PaymentProviderException exception)
        {
            return FromDatabase(payment) with { Error = exception };
        }

        // Deleted because the customer got a newer page
        if (gateway is null)
            return new PaymentCheck(payment, payment.IsSettled ? PaymentOutcome.Paid : PaymentOutcome.Failed);

        if (!Guid.TryParse(gateway.ReferenceId, out var referenceId) || referenceId != order.Id || gateway.Amount != ToCents(payment.Amount)
            || !string.Equals(gateway.Currency, payment.Currency, StringComparison.OrdinalIgnoreCase))
        {
            logger.LogError("Payrexx Gateway {GatewayId} does not match payment {PaymentId} of order {OrderId}: ignored", gatewayId, payment.Id,
                order.Id);

            return new PaymentCheck(payment, payment.IsSettled ? PaymentOutcome.Paid : PaymentOutcome.Failed);
        }

        PaymentStatus? settled = gateway.Status switch
        {
            "confirmed" => PaymentStatus.Captured,
            "partially-refunded" => PaymentStatus.PartiallyRefunded,
            "refunded" => PaymentStatus.Refunded,
            _ => null
        };

        if (settled is not null || payment.IsSettled)
            return new PaymentCheck(payment, PaymentOutcome.Paid, gateway, settled);

        // Not stored: after a declined card the customer can still pay on the same page
        var failed = gateway.Status is "cancelled" or "declined" or "error" or "expired" || payment.Status == PaymentStatus.Cancelled;

        return new PaymentCheck(payment, failed ? PaymentOutcome.Failed : PaymentOutcome.Pending, gateway);
    }

    /// <summary>
    /// Saves the payment, the order and the e-mails to send in one transaction. The webhook and the customer's page usually arrive
    /// together: the order is locked, so the second one finds nothing left to do
    /// </summary>
    private async Task Record(Guid orderId, PaymentCheck check, CancellationToken cancellationToken)
    {
        var (gateway, status) = (check.Gateway!, check.Settled!.Value);
        var brand = gateway.Brand is { Length: > MaxBrandLength } ? gateway.Brand[..MaxBrandLength] : gateway.Brand;

        var (isNew, problem) = await repository.ChangeOrder(orderId, async order =>
        {
            var payment = order.Payments.First(p => p.Id == check.Payment.Id);

            if (!payment.Settle(status, gateway.Status, gateway.IsTest, brand, gateway.PaidAt))
                return (false, null);

            var isPaidByAnother = order.Payments.Any(p => p.Id != payment.Id && p.Status == PaymentStatus.Captured);

            if (status != PaymentStatus.Captured)
            {
                if (!isPaidByAnother)
                    order.SetPaymentStatus(status == PaymentStatus.Refunded ? OrderPaymentStatus.Refunded : OrderPaymentStatus.PartiallyRefunded);

                return (true, null);
            }

            order.SetPaymentStatus(OrderPaymentStatus.Paid);
            await QueueEmails(orderId, payment.Id, cancellationToken);

            return (true, isPaidByAnother ? "already paid" : order.Status == OrderStatus.Cancelled ? "cancelled" : (string?)null);
        }, cancellationToken);

        if (isNew)
            logger.LogInformation("Payment {PaymentId} of order {OrderId} is {Status}", check.Payment.Id, orderId, status);

        if (problem is not null)
            logger.LogError("Order {OrderId} was paid although it was {Problem}: check whether to refund Payrexx Gateway {GatewayId}", orderId,
                problem, gateway.Id);
    }

    private async Task QueueEmails(Guid orderId, Guid paymentId, CancellationToken cancellationToken)
    {
        if ((await emailRepository.GetEmailsForUpdate(orderId, cancellationToken)).Count > 0)
            return;

        foreach (var kind in Enum.GetValues<OrderEmailKind>())
            emailRepository.AddEmail(OrderEmail.Create(orderId, paymentId, kind));
    }

    /// <summary>
    /// Closes the pages the customer did not pay on, so that the order cannot be paid twice. Returns whether one was paid meanwhile
    /// </summary>
    private async Task<bool> CloseEarlierPages(Order order, IReadOnlyCollection<PaymentCheck> checks, CancellationToken cancellationToken)
    {
        var open = checks.Where(check => check.Payment.Status != PaymentStatus.Cancelled).ToList();

        if (open.Count == 0)
            return false;

        // A Gateway that does not match its payment is never deleted, it may belong to someone else
        foreach (var gateway in open.Select(check => check.Gateway).OfType<PayrexxGateway>())
        {
            try
            {
                await payrexx.DeleteGateway(gateway.Id, cancellationToken);
            }
            catch (PaymentProviderException exception)
            {
                // Perhaps it was paid a moment ago. If not, the customer can go on: a page left open is still checked later
                logger.LogWarning("Payrexx Gateway {GatewayId} of order {OrderId} was not deleted: {Reason}", gateway.Id, order.Id,
                    exception.Message);

                var again = await CheckAndRecord(order, false, cancellationToken);

                if (Summarize(again) == PaymentOutcome.Paid)
                    return true;
            }
        }

        return await repository.ChangeOrder(order.Id, current =>
        {
            if (!current.IsPaid)
            {
                foreach (var payment in current.Payments.Where(p => open.Any(check => check.Payment.Id == p.Id)))
                    payment.Replace();
            }

            return Task.FromResult(current.IsPaid);
        }, cancellationToken);
    }

    /// <summary>
    /// Another request opened a page for the same order at the same moment (a double click). Both use that one
    /// </summary>
    private async Task<PaymentSessionResponseDto> UseConcurrentPage(Guid orderId, PayrexxGateway unused, CancellationToken cancellationToken)
    {
        try
        {
            await payrexx.DeleteGateway(unused.Id, cancellationToken);
        }
        catch (PaymentProviderException exception)
        {
            // Nobody has its address, so nobody can pay on it
            logger.LogWarning("Unused Payrexx Gateway {GatewayId} was not deleted: {Reason}", unused.Id, exception.Message);
        }

        var order = await repository.GetOrderWithPayments(orderId, cancellationToken) ?? throw new NotFoundException(nameof(Order), orderId);
        var checks = await CheckAndRecord(order, false, cancellationToken);

        if (order.IsPaid || Summarize(checks) == PaymentOutcome.Paid)
            return Paid();

        var link = checks.FirstOrDefault(check => check.Payment.Status == PaymentStatus.Pending && check.Gateway?.Link is not null)?.Gateway!.Link
            ?? throw new PaymentProviderException($"Another payment page of order {orderId} was opened at the same moment.");

        return new PaymentSessionResponseDto("redirect", link);
    }

    private static CreatePayrexxGateway ToGateway(Order order, string page, string language, ShopMethod method)
    {
        var address = order.BillingAddress ?? order.ShippingAddress;

        var fields = new Dictionary<string, string?>
        {
            ["email"] = order.Email,
            ["forename"] = address.FirstName,
            ["surname"] = address.LastName,
            ["street"] = $"{address.Street} {address.HouseNumber}".Trim(),
            ["postcode"] = address.PostalCode,
            ["place"] = address.City,
            ["country"] = address.CountryCode,
            ["phone"] = address.PhoneNumber
        };

        return new CreatePayrexxGateway(ToCents(order.AmountDue), order.Currency, order.Id.ToString(), $"babyin {order.OrderNumber}", language,
            PageValidity, page, $"{page}?paiement=echec", $"{page}?paiement=annule", method.Payrexx,
            fields.Where(field => !string.IsNullOrWhiteSpace(field.Value)).ToDictionary(field => field.Key, field => field.Value!));
    }

    private static int ToCents(decimal amount) => decimal.ToInt32(Math.Round(amount * 100, MidpointRounding.AwayFromZero));

    /// <summary>
    /// Only the confirmation page of this very order on our own shop is accepted, anything else could lead customers to another site
    /// </summary>
    private (string Page, string Language) ReadReturnUrl(string? returnUrl, Guid orderId)
    {
        if (Uri.TryCreate(returnUrl, UriKind.Absolute, out var uri) && uri.Scheme is "https" or "http" && uri.UserInfo.Length == 0)
        {
            var origin = uri.GetLeftPart(UriPartial.Authority);
            var path = ConfirmationPath().Match(uri.AbsolutePath);

            if (path.Success && shopOptions.Value.ReturnOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase)
                && Guid.TryParseExact(path.Groups["order"].Value, "D", out var returnOrderId) && returnOrderId == orderId)
                return ($"{origin}{uri.AbsolutePath}", path.Groups["language"].Value);
        }

        throw new BusinessRuleException("Invalid returnUrl.");
    }

    [GeneratedRegex(@"^/(?<language>fr|de|it|en)/commande/merci/(?<order>[0-9a-fA-F-]{36})\z", RegexOptions.CultureInvariant)]
    private static partial Regex ConfirmationPath();
}
