using BabyShop.Domain.Dto;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class CouponRepository(BabyShopDbContext context) : ICouponRepository
{
    ///<inheritdoc />
    public async Task CreateCoupon(Coupon coupon, CancellationToken cancellationToken)
    {
        await context.Coupons.AddAsync(coupon, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<bool> CodeExists(string code, CancellationToken cancellationToken)
        => context.Coupons.AnyAsync(c => c.Code == code, cancellationToken);

    ///<inheritdoc />
    public Task<bool> CategoryExists(Guid categoryId, CancellationToken cancellationToken)
        => context.Categories.AnyAsync(c => c.Id == categoryId, cancellationToken);

    ///<inheritdoc />
    public Task<List<CouponResponseDto>> GetCoupons(CancellationToken cancellationToken)
        => context.Coupons
            .AsNoTracking()
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CouponResponseDto(c.Id, c.Code, c.Description, c.DiscountType, c.Value, c.MinOrderAmount, c.MaxDiscountAmount,
                c.CategoryId, c.MaxRedemptions, c.MaxRedemptionsPerCustomer, c.RedemptionCount, c.FirstOrderOnly, c.StartsAt, c.EndsAt, c.IsActive))
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task<Coupon?> GetCouponByCode(string code, CancellationToken cancellationToken)
        => context.Coupons.AsNoTracking().FirstOrDefaultAsync(c => c.Code == code, cancellationToken);

    ///<inheritdoc />
    public Task<int> CountRedemptions(Guid couponId, Guid? userId, string? email, CancellationToken cancellationToken)
    {
        var normalizedEmail = email?.ToLowerInvariant();

        return context.CouponRedemptions.CountAsync(r => r.CouponId == couponId
            && ((userId != null && r.UserId == userId) || (normalizedEmail != null && r.Email.ToLower() == normalizedEmail)), cancellationToken);
    }

    ///<inheritdoc />
    public Task<bool> HasPlacedOrders(Guid? userId, string? email, CancellationToken cancellationToken)
    {
        var normalizedEmail = email?.ToLowerInvariant();

        return context.Orders.AnyAsync(o => o.Status != OrderStatus.Pending && o.Status != OrderStatus.Cancelled
            && ((userId != null && o.UserId == userId) || (normalizedEmail != null && o.Email.ToLower() == normalizedEmail)), cancellationToken);
    }

    ///<inheritdoc />
    public async Task EditCoupon(RecordRequestDto.EditCouponRequestDto requestDto, CancellationToken cancellationToken)
    {
        await context.Coupons
            .Where(data => data.Id == requestDto.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(k => k.Code, requestDto.Code)
                .SetProperty(k => k.Description, requestDto.Description)
                .SetProperty(k => k.DiscountType, requestDto.DiscountType)
                .SetProperty(k => k.Value, requestDto.Value)
                .SetProperty(k => k.MinOrderAmount, requestDto.MinOrderAmount)
                .SetProperty(k => k.MaxDiscountAmount, requestDto.MaxDiscountAmount)
                .SetProperty(k => k.CategoryId, requestDto.CategoryId)
                .SetProperty(k => k.MaxRedemptions, requestDto.MaxRedemptions)
                .SetProperty(k => k.FirstOrderOnly, requestDto.FirstOrderOnly)
                .SetProperty(k => k.StartsAt, requestDto.StartsAt)
                .SetProperty(k => k.EndsAt, requestDto.EndsAt), cancellationToken);
    }

    ///<inheritdoc />
    public async Task DeleteCoupon(Guid id, CancellationToken cancellationToken)
    {
        await context.Coupons
            .Where(data => data.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
