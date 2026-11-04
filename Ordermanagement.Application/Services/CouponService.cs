using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class CouponService(ICouponRepository repository) : ICouponService
{
    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreateCoupon(CreateCouponRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.Value < 0 || (requestDto.DiscountType == DiscountType.Percentage && requestDto.Value > 100))
            throw new BusinessRuleException("Value must be 0 or more, and at most 100 for a percentage.");

        var code = requestDto.Code.Trim().ToUpperInvariant();

        if (await repository.CodeExists(code, cancellationToken))
            throw new BusinessRuleException($"Coupon code '{code}' is already used.");

        if (requestDto.CategoryId is not null && !await repository.CategoryExists(requestDto.CategoryId.Value, cancellationToken))
            throw new NotFoundException("Category", requestDto.CategoryId.Value);

        var coupon = Coupon.Create(code, requestDto.Description, requestDto.DiscountType, requestDto.Value, requestDto.MinOrderAmount,
            requestDto.MaxDiscountAmount, requestDto.CategoryId, requestDto.MaxRedemptions, requestDto.MaxRedemptionsPerCustomer,
            requestDto.FirstOrderOnly, requestDto.StartsAt, requestDto.EndsAt);

        await repository.CreateCoupon(coupon, cancellationToken);

        return new CreatedResponseDto(coupon.Id);
    }

    ///<inheritdoc />
    public Task<List<CouponResponseDto>> GetCoupons(CancellationToken cancellationToken)
        => repository.GetCoupons(cancellationToken);

    ///<inheritdoc />
    public async Task<CouponValidationResponseDto> ValidateCoupon(ValidateCouponRequestDto requestDto, CancellationToken cancellationToken)
    {
        var coupon = await repository.GetCouponByCode(requestDto.Code.Trim().ToUpperInvariant(), cancellationToken);
        var now = DateTimeOffset.UtcNow;

        if (coupon is null || !coupon.IsActive)
            return Invalid("This coupon does not exist.");

        if (coupon.StartsAt > now || coupon.EndsAt <= now)
            return Invalid("This coupon is not valid at the moment.");

        if (coupon.MinOrderAmount is not null && requestDto.OrderAmount < coupon.MinOrderAmount)
            return Invalid($"This coupon needs an order of at least {coupon.MinOrderAmount}.");

        if (coupon.MaxRedemptions is not null && coupon.RedemptionCount >= coupon.MaxRedemptions)
            return Invalid("This coupon has been used up.");

        var email = requestDto.Email?.Trim();

        if (coupon.MaxRedemptionsPerCustomer is not null && (requestDto.UserId is not null || email is not null)
            && await repository.CountRedemptions(coupon.Id, requestDto.UserId, email, cancellationToken) >= coupon.MaxRedemptionsPerCustomer)
            return Invalid("You already used this coupon.");

        if (coupon.FirstOrderOnly && await repository.HasPlacedOrders(requestDto.UserId, email, cancellationToken))
            return Invalid("This coupon is only for your first order.");

        var discount = coupon.DiscountType == DiscountType.Percentage
            ? Math.Round(requestDto.OrderAmount * coupon.Value / 100, 2)
            : coupon.Value;

        if (coupon.MaxDiscountAmount is not null)
            discount = Math.Min(discount, coupon.MaxDiscountAmount.Value);

        return new CouponValidationResponseDto(true, null, Math.Min(discount, requestDto.OrderAmount));
    }

    ///<inheritdoc />
    public async Task EditCoupon(EditCouponRequestDto requestDto, CancellationToken cancellationToken)
    {
        await repository.EditCoupon(requestDto, cancellationToken);
    }

    ///<inheritdoc />
    public async Task DeleteCoupon(Guid id, CancellationToken cancellationToken)
    {
        await repository.DeleteCoupon(id, cancellationToken);
    }

    private static CouponValidationResponseDto Invalid(string reason) => new(false, reason, 0);
}
