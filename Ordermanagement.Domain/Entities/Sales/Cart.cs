namespace BabyShop.Domain.Entities;

public class Cart
{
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
    /// User Id (null for guests)
    /// </summary>
    public Guid? UserId { get; private set; }
    public User? User { get; private set; }

    /// <summary>
    /// Anonymous Id (cookie id for guests)
    /// </summary>
    public Guid? AnonymousId { get; private set; }

    /// <summary>
    /// Coupon Code
    /// </summary>
    public string? CouponCode { get; private set; }

    /// <summary>
    /// Expires At
    /// </summary>
    public DateTimeOffset? ExpiresAt { get; private set; }

    public ICollection<CartItem> Items { get; private set; } = new List<CartItem>();

    private Cart() { }

    private Cart(Guid? userId, Guid? anonymousId, DateTimeOffset? expiresAt)
    {
        UserId = userId;
        AnonymousId = anonymousId;
        ExpiresAt = expiresAt;
    }

    public static Cart Create(Guid? userId, Guid? anonymousId, DateTimeOffset? expiresAt) => new Cart(userId, anonymousId, expiresAt);
}
