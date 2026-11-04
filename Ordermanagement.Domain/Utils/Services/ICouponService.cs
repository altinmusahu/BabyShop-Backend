using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface ICouponService
{
    /// <summary>
    /// Creates a Coupon
    /// </summary>
    Task<CreatedResponseDto> CreateCoupon(CreateCouponRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all Coupons
    /// </summary>
    Task<List<CouponResponseDto>> GetCoupons(CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Coupon can be used and calculates the discount
    /// </summary>
    Task<CouponValidationResponseDto> ValidateCoupon(ValidateCouponRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Edits coupon
    /// </summary>
    Task EditCoupon(EditCouponRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes coupon
    /// </summary>
    Task DeleteCoupon(Guid id, CancellationToken cancellationToken);
}
