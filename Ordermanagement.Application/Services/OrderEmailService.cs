using BabyShop.Application.OrderEmails;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class OrderEmailService(IOrderEmailRepository repository, IPaymentRepository paymentRepository, IEmailSender emailSender,
    IOptions<ShopSettings> shopOptions, ILogger<OrderEmailService> logger) : IOrderEmailService
{
    /// <summary>
    /// If the API stops while sending, the e-mail is tried again after this time
    /// </summary>
    private static readonly TimeSpan Reservation = TimeSpan.FromMinutes(2);

    ///<inheritdoc />
    public async Task SendDueEmails(CancellationToken cancellationToken)
    {
        if (!emailSender.IsConfigured)
            return;

        while (await repository.ClaimNextDue(Reservation, cancellationToken) is { } email)
        {
            await Send(email, cancellationToken);

            await repository.SaveChanges(cancellationToken);
        }
    }

    ///<inheritdoc />
    public async Task<List<OrderEmailResponseDto>> GetEmails(Guid orderId, CancellationToken cancellationToken)
    {
        _ = await paymentRepository.GetOrder(orderId, cancellationToken) ?? throw new NotFoundException(nameof(Order), orderId);

        return await repository.GetEmails(orderId, cancellationToken);
    }

    ///<inheritdoc />
    public async Task<List<OrderEmailResponseDto>> SendAgain(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await paymentRepository.GetOrderWithPayments(orderId, cancellationToken) ?? throw new NotFoundException(nameof(Order), orderId);

        var payment = order.Payments.Where(p => p.IsSettled).MaxBy(p => p.CapturedAt)
            ?? throw new ConflictException("This order is not paid: the invoice would be wrong.");

        var emails = await repository.GetEmailsForUpdate(orderId, cancellationToken);

        foreach (var email in emails)
            email.SendAgain();

        // Paid before this API sent e-mails, or recorded by hand
        foreach (var kind in Enum.GetValues<OrderEmailKind>().Except(emails.Select(e => e.Kind)))
            repository.AddEmail(OrderEmail.Create(orderId, payment.Id, kind));

        await repository.SaveChanges(cancellationToken);

        return await repository.GetEmails(orderId, cancellationToken);
    }

    ///<inheritdoc />
    public async Task<int> RetryFailed(CancellationToken cancellationToken)
    {
        var emails = await repository.GetFailedEmailsForUpdate(cancellationToken);

        foreach (var email in emails)
            email.SendAgain();

        await repository.SaveChanges(cancellationToken);

        return emails.Count;
    }

    private async Task Send(OrderEmail email, CancellationToken cancellationToken)
    {
        EmailSendResult result;

        try
        {
            var message = OrderEmailComposer.Compose(email.Kind, email.Order, email.Payment, shopOptions.Value);

            result = await emailSender.Send(message, email.IdempotencyKey, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // One e-mail that cannot be made must not stop the others
            logger.LogError(exception, "The {Kind} e-mail of order {OrderId} could not be made", email.Kind, email.OrderId);

            email.RetryLater($"Could not be made: {exception.GetType().Name}");
            return;
        }

        if (result.IsSent)
        {
            email.MarkSent();
            return;
        }

        if (result.CanRetry)
        {
            email.RetryLater(result.Error!);
            logger.LogWarning("The {Kind} e-mail of order {OrderId} was not sent (try {Attempt}): {Error}", email.Kind, email.OrderId,
                email.Attempts, result.Error);
        }
        else
        {
            email.Fail(result.Error!);
        }

        if (email.Status == OrderEmailStatus.Failed)
            logger.LogError("The {Kind} e-mail of order {OrderId} was given up: {Error}. Fix the setup, then call "
                + "POST /api/orders/emails/retry-failed", email.Kind, email.OrderId, result.Error);
    }
}
