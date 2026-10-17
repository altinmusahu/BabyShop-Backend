namespace BabyShop.Domain.Entities;

public class CouponRedemption
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Coupon Id
    /// </summary>
    public Guid CouponId { get; private set; }
    public Coupon Coupon { get; private set; } = null!;

    /// <summary>
    /// Order Id
    /// </summary>
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; } = null!;

    /// <summary>
    /// User Id
    /// </summary>
    public Guid? UserId { get; private set; }
    public User? User { get; private set; }

    /// <summary>
    /// Email (to limit guest redemptions too)
    /// </summary>
    public string Email { get; private set; } = null!;

    /// <summary>
    /// Discount Amount
    /// </summary>
    public decimal DiscountAmount { get; private set; }

    /// <summary>
    /// Created At
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    private CouponRedemption() { }

    private CouponRedemption(Guid couponId, Guid orderId, Guid? userId, string email, decimal discountAmount)
    {
        CouponId = couponId;
        OrderId = orderId;
        UserId = userId;
        Email = email;
        DiscountAmount = discountAmount;
    }

    public static CouponRedemption Create(Guid couponId, Guid orderId, Guid? userId, string email, decimal discountAmount)
        => new CouponRedemption(couponId, orderId, userId, email, discountAmount);
}
