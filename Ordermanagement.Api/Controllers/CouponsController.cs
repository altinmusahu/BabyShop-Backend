using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/coupons")]
public class CouponsController(ICouponService couponService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreatedResponseDto>> CreateCoupon(CreateCouponRequestDto requestDto, CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await couponService.CreateCoupon(requestDto, cancellationToken));

    [HttpGet]
    public async Task<ActionResult<List<CouponResponseDto>>> GetCoupons(CancellationToken cancellationToken)
        => await couponService.GetCoupons(cancellationToken);

    /// <summary>
    /// Checks a Coupon for an order amount and returns the discount
    /// </summary>
    [HttpPost("validate")]
    public async Task<ActionResult<CouponValidationResponseDto>> ValidateCoupon(ValidateCouponRequestDto requestDto, CancellationToken cancellationToken)
        => await couponService.ValidateCoupon(requestDto, cancellationToken);
}
