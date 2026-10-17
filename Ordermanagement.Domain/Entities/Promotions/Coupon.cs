using BabyShop.Domain.Enums;
using Ordermanagement.Domain.Entities;

namespace BabyShop.Domain.Entities;

/// <summary>
/// Promo code. A discount, not money: it lowers the VAT base
/// </summary>
public class Coupon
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
    /// Code
    /// </summary>
    public string Code { get; private set; } = null!;

    /// <summary>
    /// Description
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Discount Type
    /// </summary>
    public DiscountType DiscountType { get; private set; }

    /// <summary>
    /// Value (percent or amount, depending on DiscountType)
    /// </summary>
    public decimal Value { get; private set; }

    /// <summary>
    /// Min Order Amount
    /// </summary>
    public decimal? MinOrderAmount { get; private set; }

    /// <summary>
    /// Max Discount Amount
    /// </summary>
    public decimal? MaxDiscountAmount { get; private set; }

    /// <summary>
    /// Category Id (limits the coupon to one category)
    /// </summary>
    public Guid? CategoryId { get; private set; }
    public Category? Category { get; private set; }

    /// <summary>
    /// Max Redemptions
    /// </summary>
    public int? MaxRedemptions { get; private set; }

    /// <summary>
    /// Max Redemptions Per Customer
    /// </summary>
    public int? MaxRedemptionsPerCustomer { get; private set; }

    /// <summary>
    /// Redemption Count
    /// </summary>
    public int RedemptionCount { get; private set; }

    /// <summary>
    /// First Order Only
    /// </summary>
    public bool FirstOrderOnly { get; private set; }

    /// <summary>
    /// Starts At
    /// </summary>
    public DateTimeOffset? StartsAt { get; private set; }

    /// <summary>
    /// Ends At
    /// </summary>
    public DateTimeOffset? EndsAt { get; private set; }

    /// <summary>
    /// Is Active
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Row Version (concurrency token, mapped to PostgreSQL xmin)
    /// </summary>
    public uint RowVersion { get; private set; }

    public ICollection<CouponRedemption> Redemptions { get; private set; } = new List<CouponRedemption>();

    private Coupon() { }

    private Coupon(string code, string? description, DiscountType discountType, decimal value, decimal? minOrderAmount, decimal? maxDiscountAmount,
        Guid? categoryId, int? maxRedemptions, int? maxRedemptionsPerCustomer, bool firstOrderOnly, DateTimeOffset? startsAt, DateTimeOffset? endsAt)
    {
        Code = code;
        Description = description;
        DiscountType = discountType;
        Value = value;
        MinOrderAmount = minOrderAmount;
        MaxDiscountAmount = maxDiscountAmount;
        CategoryId = categoryId;
        MaxRedemptions = maxRedemptions;
        MaxRedemptionsPerCustomer = maxRedemptionsPerCustomer;
        FirstOrderOnly = firstOrderOnly;
        StartsAt = startsAt;
        EndsAt = endsAt;
        IsActive = true;
    }

    public static Coupon Create(string code, string? description, DiscountType discountType, decimal value, decimal? minOrderAmount,
        decimal? maxDiscountAmount, Guid? categoryId, int? maxRedemptions, int? maxRedemptionsPerCustomer, bool firstOrderOnly,
        DateTimeOffset? startsAt, DateTimeOffset? endsAt)
        => new Coupon(code, description, discountType, value, minOrderAmount, maxDiscountAmount, categoryId, maxRedemptions,
            maxRedemptionsPerCustomer, firstOrderOnly, startsAt, endsAt);
}
