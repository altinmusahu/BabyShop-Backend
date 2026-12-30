using System.Globalization;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

public class Payment
{
    /// <summary>
    /// The storefront's old Node server stored Payrexx payments as Manual with this prefix before the Gateway id
    /// </summary>
    public const string LegacyPayrexxPrefix = "payrexx:";

    private const string TestSuffix = " (test)";

    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Created At
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Updated At
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; private set; }

    /// <summary>
    /// Order Id
    /// </summary>
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; } = null!;

    /// <summary>
    /// Provider
    /// </summary>
    public PaymentProvider Provider { get; private set; }

    /// <summary>
    /// Method
    /// </summary>
    public PaymentMethod Method { get; private set; }

    /// <summary>
    /// Status
    /// </summary>
    public PaymentStatus Status { get; private set; }

    /// <summary>
    /// Amount
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Refunded Amount
    /// </summary>
    public decimal RefundedAmount { get; private set; }

    /// <summary>
    /// Currency
    /// </summary>
    public string Currency { get; private set; } = null!;

    /// <summary>
    /// Payment Id at the provider
    /// </summary>
    public string? ProviderPaymentId { get; private set; }

    /// <summary>
    /// Raw status at the provider
    /// </summary>
    public string? ProviderStatus { get; private set; }

    /// <summary>
    /// Failure Code
    /// </summary>
    public string? FailureCode { get; private set; }

    /// <summary>
    /// Failure Message
    /// </summary>
    public string? FailureMessage { get; private set; }

    /// <summary>
    /// Card Brand
    /// </summary>
    public string? CardBrand { get; private set; }

    /// <summary>
    /// Card Last 4 digits
    /// </summary>
    public string? CardLast4 { get; private set; }

    /// <summary>
    /// Authorized At
    /// </summary>
    public DateTimeOffset? AuthorizedAt { get; private set; }

    /// <summary>
    /// Captured At
    /// </summary>
    public DateTimeOffset? CapturedAt { get; private set; }

    /// <summary>
    /// Row Version (concurrency token, mapped to PostgreSQL xmin)
    /// </summary>
    public uint RowVersion { get; private set; }

    public ICollection<Refund> Refunds { get; private set; } = new List<Refund>();

    /// <summary>
    /// Whether the money arrived, also when it was refunded later
    /// </summary>
    public bool IsSettled => Status is PaymentStatus.Captured or PaymentStatus.PartiallyRefunded or PaymentStatus.Refunded;

    /// <summary>
    /// Whether it was paid in the provider's test mode
    /// </summary>
    public bool IsTest => ProviderStatus?.EndsWith(TestSuffix, StringComparison.Ordinal) == true;

    /// <summary>
    /// Whether it was paid on a Payrexx page, including the payments stored by the old Node server
    /// </summary>
    public bool IsPayrexx => Provider == PaymentProvider.Payrexx
        || (Provider == PaymentProvider.Manual && ProviderPaymentId?.StartsWith(LegacyPayrexxPrefix, StringComparison.Ordinal) == true);

    /// <summary>
    /// Id of the Payrexx Gateway, or null if this is not a Payrexx payment or the id is unusable
    /// </summary>
    public long? PayrexxGatewayId
    {
        get
        {
            if (!IsPayrexx)
                return null;

            var id = Provider == PaymentProvider.Manual ? ProviderPaymentId![LegacyPayrexxPrefix.Length..] : ProviderPaymentId;

            return long.TryParse(id, NumberStyles.None, CultureInfo.InvariantCulture, out var gatewayId) ? gatewayId : null;
        }
    }

    private Payment() { }

    private Payment(Guid orderId, PaymentProvider provider, PaymentMethod method, decimal amount, string currency, string? providerPaymentId)
    {
        OrderId = orderId;
        Provider = provider;
        Method = method;
        Amount = amount;
        Currency = currency;
        ProviderPaymentId = providerPaymentId;
        Status = PaymentStatus.Pending;
    }

    public static Payment Create(Guid orderId, PaymentProvider provider, PaymentMethod method, decimal amount, string currency, string? providerPaymentId)
        => new Payment(orderId, provider, method, amount, currency, providerPaymentId);

    public void UpdateStatus(PaymentStatus status, string? providerStatus, string? failureCode, string? failureMessage, string? cardBrand,
        string? cardLast4)
    {
        Status = status;
        ProviderStatus = providerStatus ?? ProviderStatus;
        FailureCode = failureCode;
        FailureMessage = failureMessage;
        CardBrand = cardBrand ?? CardBrand;
        CardLast4 = cardLast4 ?? CardLast4;

        if (status == PaymentStatus.Authorized)
            AuthorizedAt ??= DateTimeOffset.UtcNow;

        if (status == PaymentStatus.Captured)
            CapturedAt ??= DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Records what the provider confirmed. It only moves forward (paid, partly refunded, refunded), so a late or repeated
    /// answer changes nothing. Returns false if there was nothing new to record
    /// </summary>
    public bool Settle(PaymentStatus status, string providerStatus, bool isTest, string? cardBrand, DateTimeOffset? paidAt)
    {
        if (SettledRank(status) <= SettledRank(Status))
            return false;

        CapturedAt ??= paidAt?.ToUniversalTime() ?? DateTimeOffset.UtcNow;
        UpdateStatus(status, isTest ? providerStatus + TestSuffix : providerStatus, null, null, cardBrand, null);

        if (status == PaymentStatus.Refunded)
            RefundedAmount = Amount;

        return true;
    }

    /// <summary>
    /// The customer got a newer payment page. Not final: if the provider confirms this payment later, that still counts
    /// </summary>
    public void Replace()
    {
        if (!IsSettled)
            Status = PaymentStatus.Cancelled;
    }

    private static int SettledRank(PaymentStatus status) => status switch
    {
        PaymentStatus.Captured => 1,
        PaymentStatus.PartiallyRefunded => 2,
        PaymentStatus.Refunded => 3,
        _ => 0
    };

    public void AddRefund(decimal amount)
    {
        if (Status is not (PaymentStatus.Captured or PaymentStatus.PartiallyRefunded))
            throw new BusinessRuleException($"Only a captured payment can be refunded (current status: {Status}).");

        if (amount <= 0 || RefundedAmount + amount > Amount)
            throw new BusinessRuleException($"Refund must be between 0 and {Amount - RefundedAmount}.");

        RefundedAmount += amount;
        Status = RefundedAmount == Amount ? PaymentStatus.Refunded : PaymentStatus.PartiallyRefunded;
    }
}
