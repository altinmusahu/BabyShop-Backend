using BabyShop.Domain.Entities;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class ShippingMethodRepository(BabyShopDbContext context) : IShippingMethodRepository
{
    ///<inheritdoc />
    public async Task CreateShippingMethod(ShippingMethod shippingMethod, CancellationToken cancellationToken)
    {
        await context.ShippingMethods.AddAsync(shippingMethod, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<bool> CodeExists(string code, CancellationToken cancellationToken)
        => context.ShippingMethods.AnyAsync(s => s.Code == code, cancellationToken);

    ///<inheritdoc />
    public Task<List<ShippingMethodResponseDto>> GetShippingMethods(string language, CancellationToken cancellationToken)
        => context.ShippingMethods
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.SortOrder)
            .Select(s => new ShippingMethodResponseDto(
                s.Id,
                s.Code,
                s.Carrier,
                s.Translations.Where(t => t.Language == language).Select(t => t.Name).FirstOrDefault(),
                s.Translations.Where(t => t.Language == language).Select(t => t.Description).FirstOrDefault(),
                s.Price,
                s.FreeShippingThreshold,
                s.MinDeliveryDays,
                s.MaxDeliveryDays))
            .ToListAsync(cancellationToken);
}
