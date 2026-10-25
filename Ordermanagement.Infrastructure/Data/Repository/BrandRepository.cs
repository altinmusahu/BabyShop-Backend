using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using Ordermanagement.Domain.Entities;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class BrandRepository(BabyShopDbContext context) : IBrandRepository
{
    ///<inheritdoc />
    public async Task CreateBrand(Brand brand, CancellationToken cancellationToken)
    {
        await context.Brands.AddAsync(brand, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<bool> SlugExists(string slug, CancellationToken cancellationToken)
        => context.Brands.AnyAsync(b => b.Slug == slug, cancellationToken);

    ///<inheritdoc />
    public Task<List<BrandResponseDto>> GetBrands(CancellationToken cancellationToken)
        => context.Brands
            .AsNoTracking()
            .OrderBy(b => b.Name)
            .Select(b => new BrandResponseDto(b.Id, b.Name, b.Slug, b.LogoUrl, b.IsActive))
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task<BrandResponseDto?> GetBrandById(Guid id, CancellationToken cancellationToken)
        => context.Brands
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BrandResponseDto(b.Id, b.Name, b.Slug, b.LogoUrl, b.IsActive))
            .FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public Task<Brand?> GetBrandForUpdate(Guid id, CancellationToken cancellationToken)
        => context.Brands.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    ///<inheritdoc />
    public Task<bool> HasProducts(Guid id, CancellationToken cancellationToken)
        => context.Products.AnyAsync(p => p.BrandId == id, cancellationToken);

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken)
        => context.SaveChangesAsync(cancellationToken);

    ///<inheritdoc />
    public async Task DeleteBrand(Brand brand, CancellationToken cancellationToken)
    {
        context.Brands.Remove(brand);

        await context.SaveChangesAsync(cancellationToken);
    }
}
