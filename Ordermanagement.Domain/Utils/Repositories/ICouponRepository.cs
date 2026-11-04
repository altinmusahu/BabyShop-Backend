using BabyShop.Domain.Entities;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface ICouponRepository
{
    /// <summary>
    /// Creates a Coupon in database
    /// </summary>
    Task CreateCoupon(Coupon coupon, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a coupon code is already used
    /// </summary>
    Task<bool> CodeExists(string code, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Category exists
    /// </summary>
    Task<bool> CategoryExists(Guid categoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns all Coupons, newest first
    /// </summary>
    Task<List<CouponResponseDto>> GetCoupons(CancellationToken cancellationToken);

    /// <summary>
    /// Returns a Coupon by code (read only), or null
    /// </summary>
    Task<Coupon?> GetCouponByCode(string code, CancellationToken cancellationToken);

    /// <summary>
    /// Counts how often a customer (by user id or email) used a Coupon
    /// </summary>
    Task<int> CountRedemptions(Guid couponId, Guid? userId, string? email, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a customer (by user id or email) already placed an Order
    /// </summary>
    Task<bool> HasPlacedOrders(Guid? userId, string? email, CancellationToken cancellationToken);

    /// <summary>
    /// Edits coupon
    /// </summary>
    Task EditCoupon(EditCouponRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes coupon
    /// </summary>
    Task DeleteCoupon(Guid id, CancellationToken cancellationToken);
}
