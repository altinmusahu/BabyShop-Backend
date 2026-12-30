using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

/// <summary>
/// An e-mail of a paid order, saved together with the payment and sent later by a background service (outbox).
/// Unique (OrderId, Kind): the row is also the proof that this e-mail was already sent
/// </summary>
public class OrderEmail
{
    /// <summary>
    /// After this many tries (about two days) an e-mail counts as failed
    /// </summary>
    private const int MaxAttempts = 50;

    private const int MaxErrorLength = 500;

    private static readonly TimeSpan[] RetryDelays =
    [
        TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(30), TimeSpan.FromMinutes(2), TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(30),
        TimeSpan.FromHours(1)
    ];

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
    /// The Payment the e-mail is about
    /// </summary>
    public Guid PaymentId { get; private set; }
    public Payment Payment { get; private set; } = null!;

    /// <summary>
    /// Kind
    /// </summary>
    public OrderEmailKind Kind { get; private set; }

    /// <summary>
    /// Status
    /// </summary>
    public OrderEmailStatus Status { get; private set; }

    /// <summary>
    /// How often an administrator asked to send it again. Part of the idempotency key
    /// </summary>
    public int Resends { get; private set; }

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
    public string IdempotencyKey
    {
        get
        {
            var key = $"order-{Kind.ToString().ToLowerInvariant()}/{OrderId}";

            return Resends == 0 ? key : $"{key}/{Resends}";
        }
    }

    private OrderEmail() { }

    private OrderEmail(Guid orderId, Guid paymentId, OrderEmailKind kind)
    {
        OrderId = orderId;
        PaymentId = paymentId;
        Kind = kind;
        Status = OrderEmailStatus.Pending;
        NextAttemptAt = DateTimeOffset.UtcNow;
    }

    public static OrderEmail Create(Guid orderId, Guid paymentId, OrderEmailKind kind)
        => new OrderEmail(orderId, paymentId, kind);

    public void MarkSent()
    {
        Status = OrderEmailStatus.Sent;
        SentAt = DateTimeOffset.UtcNow;
        LastError = null;
    }

    /// <summary>
    /// It may work later (network, too many requests, provider down)
    /// </summary>
    public void RetryLater(string error)
    {
        LastError = Shorten(error);

        if (Attempts >= MaxAttempts)
            Status = OrderEmailStatus.Failed;
        else
            NextAttemptAt = DateTimeOffset.UtcNow + RetryDelays[Math.Clamp(Attempts - 1, 0, RetryDelays.Length - 1)];
    }

    /// <summary>
    /// The provider refused it (key, unverified domain…): trying again does not help until the setup is fixed
    /// </summary>
    public void Fail(string error)
    {
        LastError = Shorten(error);
        Status = OrderEmailStatus.Failed;
    }

    /// <summary>
    /// Sends it again. One that is still waiting is only tried now, so the customer does not get it twice
    /// </summary>
    public void SendAgain()
    {
        if (Status != OrderEmailStatus.Pending)
        {
            Status = OrderEmailStatus.Pending;
            Resends++;
            Attempts = 0;
        }

        NextAttemptAt = DateTimeOffset.UtcNow;
    }

    private static string Shorten(string error) => error.Length <= MaxErrorLength ? error : error[..MaxErrorLength];
}
