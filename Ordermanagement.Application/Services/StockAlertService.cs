using System.Net.Mail;
using BabyShop.Application.OrderEmails;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Application.Services;

public class StockAlertService(IStockAlertRepository repository, IEmailSender emailSender, IOptions<ShopSettings> shopOptions,
    ILogger<StockAlertService> logger) : IStockAlertService
{
    private const int MaxEmailLength = 320;

    /// <summary>
    /// Anyone can type any address here, so nobody can be signed up for the whole shop
    /// </summary>
    private const int MaxOpenAlerts = 20;

    /// <summary>
    /// Per round, so that many alerts do not hold up the e-mails of paid orders
    /// </summary>
    private const int MaxPerRound = 20;

    /// <summary>
    /// If the API stops while sending, the alert is tried again after this time
    /// </summary>
    private static readonly TimeSpan Reservation = TimeSpan.FromMinutes(2);

    ///<inheritdoc />
    public async Task CreateAlert(Guid productVariantId, CreateStockAlertRequestDto requestDto, IEnumerable<string> languages,
        CancellationToken cancellationToken)
    {
        var email = ReadEmail(requestDto.Email);

        var available = await repository.GetAvailable(productVariantId, cancellationToken)
            ?? throw new NotFoundException(nameof(ProductVariant), productVariantId);

        if (available > 0)
            throw new BusinessRuleException("This product is in stock.");

        if (await repository.GetOpenAlertForUpdate(productVariantId, email, cancellationToken) is { } open)
        {
            open.Restart();
            await repository.SaveChanges(cancellationToken);
            return;
        }

        if (await repository.CountOpenAlerts(email, cancellationToken) >= MaxOpenAlerts)
            throw new BusinessRuleException($"No more than {MaxOpenAlerts} stock alerts per e-mail address.");

        await repository.AddAlert(StockAlert.Create(productVariantId, email, ReadLanguage(languages)), cancellationToken);
    }

    ///<inheritdoc />
    public async Task<bool> SendDueAlerts(CancellationToken cancellationToken)
    {
        if (!emailSender.IsConfigured)
            return false;

        for (var i = 0; i < MaxPerRound; i++)
        {
            if (await repository.ClaimNextDue(Reservation, cancellationToken) is not { } alert)
                return false;

            await Send(alert, cancellationToken);

            await repository.SaveChanges(cancellationToken);
        }

        return true;
    }

    ///<inheritdoc />
    public async Task<int> RetryFailed(CancellationToken cancellationToken)
    {
        var alerts = await repository.GetFailedAlertsForUpdate(cancellationToken);

        foreach (var alert in alerts)
            alert.Restart();

        await repository.SaveChanges(cancellationToken);

        return alerts.Count;
    }

    private async Task Send(StockAlert alert, CancellationToken cancellationToken)
    {
        EmailSendResult result;

        try
        {
            result = await emailSender.Send(StockAlertEmail.Compose(alert, shopOptions.Value), alert.IdempotencyKey, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // One e-mail that cannot be made must not stop the others
            logger.LogError(exception, "Stock alert {AlertId} could not be made", alert.Id);

            alert.RetryLater($"Could not be made: {exception.GetType().Name}");
            return;
        }

        if (result.IsSent)
        {
            alert.MarkSent();
            return;
        }

        if (result.CanRetry)
        {
            alert.RetryLater(result.Error!);
            logger.LogWarning("Stock alert {AlertId} was not sent (try {Attempt}): {Error}", alert.Id, alert.Attempts, result.Error);
        }
        else
        {
            alert.Fail(result.Error!);
        }

        if (alert.Status == StockAlertStatus.Failed)
            logger.LogError("Stock alert {AlertId} was given up: {Error}. Fix the setup, then call POST /api/orders/emails/retry-failed", alert.Id,
                result.Error);
    }

    /// <summary>
    /// The address alone ("a@b.ch"), in lower case so that the same one is not saved twice
    /// </summary>
    private static string ReadEmail(string? value)
    {
        var email = value?.Trim() ?? string.Empty;

        if (email.Length > MaxEmailLength || !MailAddress.TryCreate(email, out var address) || address.Address != email
            || !address.Host.Contains('.'))
            throw new BusinessRuleException("A valid e-mail address is required.");

        return email.ToLowerInvariant();
    }

    /// <summary>
    /// The first of the customer's languages that the e-mails are written in ("de-CH" is "de"), French otherwise
    /// </summary>
    private static string ReadLanguage(IEnumerable<string> languages)
        => languages.Select(language => language.Split('-')[0].ToLowerInvariant()).FirstOrDefault(language => OrderEmailTexts.LanguageFor(language) == language)
            ?? OrderEmailTexts.LanguageFor(null);
}
