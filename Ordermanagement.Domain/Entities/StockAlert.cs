using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils;

namespace BabyShop.Domain.Entities;

/// <summary>
/// Someone asked for one e-mail when a sold-out Product Variant is back in stock
/// </summary>
public class StockAlert
{
    private const int MaxErrorLength = 500;

    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Created At
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Product Variant Id
    /// </summary>
    public Guid ProductVariantId { get; private set; }
    public ProductVariant ProductVariant { get; private set; } = null!;

    /// <summary>
    /// Email, in lower case
    /// </summary>
    public string Email { get; private set; } = null!;

    /// <summary>
    /// Language of the e-mail
    /// </summary>
    public string Language { get; private set; } = null!;

    /// <summary>
    /// Status
    /// </summary>
    public StockAlertStatus Status { get; private set; }

    /// <summary>
    /// How often it was started again after it had failed. Part of the idempotency key
    /// </summary>
    public int Restarts { get; private set; }

    /// <summary>
    /// How often sending was tried
    /// </summary>
    public int Attempts { get; private set; }

    /// <summary>
    /// Not tried before this time
    /// </summary>
    public DateTimeOffset NextAttemptAt { get; private set; }

    /// <summary>
    /// Sent At
    /// </summary>
    public DateTimeOffset? SentAt { get; private set; }

    /// <summary>
    /// Last Error
    /// </summary>
    public string? LastError { get; private set; }

    /// <summary>
    /// The provider sends an e-mail with the same key only once, so a repeated try cannot arrive twice
    /// </summary>
    public string IdempotencyKey => Restarts == 0 ? $"stock-alert/{Id}" : $"stock-alert/{Id}/{Restarts}";

    private StockAlert() { }

    private StockAlert(Guid productVariantId, string email, string language)
    {
        ProductVariantId = productVariantId;
        Email = email;
        Language = language;
        Status = StockAlertStatus.Waiting;
        NextAttemptAt = DateTimeOffset.UtcNow;
    }

    public static StockAlert Create(Guid productVariantId, string email, string language)
        => new StockAlert(productVariantId, email, language);

    public void MarkSent()
    {
        Status = StockAlertStatus.Sent;
        SentAt = DateTimeOffset.UtcNow;
        LastError = null;
    }

    /// <summary>
    /// It may work later (network, too many requests, provider down)
    /// </summary>
    public void RetryLater(string error)
    {
        LastError = Shorten(error);

        if (Attempts >= EmailRetry.MaxAttempts)
            Status = StockAlertStatus.Failed;
        else
            NextAttemptAt = DateTimeOffset.UtcNow + EmailRetry.DelayAfter(Attempts);
    }

    /// <summary>
    /// The provider refused it (key, unverified domain…): trying again does not help until the setup is fixed
    /// </summary>
    public void Fail(string error)
    {
        LastError = Shorten(error);
        Status = StockAlertStatus.Failed;
    }

    /// <summary>
    /// Waits again after it had failed
    /// </summary>
    public void Restart()
    {
        if (Status != StockAlertStatus.Failed)
            return;

        Status = StockAlertStatus.Waiting;
        Restarts++;
        Attempts = 0;
        NextAttemptAt = DateTimeOffset.UtcNow;
    }

    private static string Shorten(string error) => error.Length <= MaxErrorLength ? error : error[..MaxErrorLength];
}
