using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

/// <summary>
/// Raw webhook from a payment provider. Unique (Provider, EventId) makes handling idempotent
/// </summary>
public class PaymentWebhookEvent
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Provider
    /// </summary>
    public PaymentProvider Provider { get; private set; }

    /// <summary>
    /// Event Id at the provider
    /// </summary>
    public string EventId { get; private set; } = null!;

    /// <summary>
    /// Event Type
    /// </summary>
    public string EventType { get; private set; } = null!;

    /// <summary>
    /// Payload (raw body as received)
    /// </summary>
    public string Payload { get; private set; } = null!;

    /// <summary>
    /// Received At
    /// </summary>
    public DateTimeOffset ReceivedAt { get; private set; }

    /// <summary>
    /// Processed At
    /// </summary>
    public DateTimeOffset? ProcessedAt { get; private set; }

    /// <summary>
    /// Error
    /// </summary>
    public string? Error { get; private set; }

    private PaymentWebhookEvent() { }

    private PaymentWebhookEvent(PaymentProvider provider, string eventId, string eventType, string payload)
    {
        Provider = provider;
        EventId = eventId;
        EventType = eventType;
        Payload = payload;
    }

    public static PaymentWebhookEvent Create(PaymentProvider provider, string eventId, string eventType, string payload)
        => new PaymentWebhookEvent(provider, eventId, eventType, payload);
}
