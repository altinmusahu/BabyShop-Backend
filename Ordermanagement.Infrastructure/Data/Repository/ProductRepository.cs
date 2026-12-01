using BabyShop.Domain.Entities;
using BabyShop.Domain.Pagination;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class ProductRepository(BabyShopDbContext context) : IProductRepository
{
    ///<inheritdoc />
    public async Task CreateProduct(Product product, CancellationToken cancellationToken)
    {
        await context.Products.AddAsync(product, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public async Task CreateVariant(ProductVariant variant, CancellationToken cancellationToken)
    {
        // Adding generates the variant id, which the stock row needs
        await context.ProductVariants.AddAsync(variant, cancellationToken);
        await context.StockItems.AddAsync(StockItems.Create(variant.Id, 0, 0, 0), cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public async Task CreateImage(ProductImages image, CancellationToken cancellationToken)
    {
        await context.ProductImages.AddAsync(image, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<Product?> GetProductForUpdate(Guid productId, CancellationToken cancellationToken)
        => context.Products.FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);

    ///<inheritdoc />
    public Task<ProductTranslations?> GetTranslationForUpdate(Guid productId, string language, CancellationToken cancellationToken)
        => context.ProductTranslations.FirstOrDefaultAsync(t => t.ProductId == productId && t.Language == language, cancellationToken);

    ///<inheritdoc />
    public async Task AddTranslation(ProductTranslations translation, CancellationToken cancellationToken)
        => await context.ProductTranslations.AddAsync(translation, cancellationToken);

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken)
        => context.SaveChangesAsync(cancellationToken);

    ///<inheritdoc />
    public Task<List<ProductImages>> GetPrimaryImagesForUpdate(Guid productId, CancellationToken cancellationToken)
        => context.ProductImages
            .Where(i => i.ProductId == productId && i.IsPrimary)
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task<bool> ProductExists(Guid productId, CancellationToken cancellationToken)
        => context.Products.AnyAsync(p => p.Id == productId, cancellationToken);

    ///<inheritdoc />
    public Task<bool> CategoryExists(Guid categoryId, CancellationToken cancellationToken)
        => context.Categories.AnyAsync(c => c.Id == categoryId, cancellationToken);

    ///<inheritdoc />
    public Task<bool> BrandExists(Guid brandId, CancellationToken cancellationToken)
        => context.Brands.AnyAsync(b => b.Id == brandId, cancellationToken);

    ///<inheritdoc />
    public Task<bool> AgeRangeExists(Guid ageRangeId, CancellationToken cancellationToken)
        => context.AgeRanges.AnyAsync(a => a.Id == ageRangeId, cancellationToken);

    ///<inheritdoc />
    public Task<bool> BarcodeExists(string barcode, CancellationToken cancellationToken)
        => context.ProductVariants.AnyAsync(v => v.Barcode == barcode, cancellationToken);

    ///<inheritdoc />
    public Task<bool> VariantBelongsToProduct(Guid productId, Guid variantId, CancellationToken cancellationToken)
        => context.ProductVariants.AnyAsync(v => v.Id == variantId && v.ProductId == productId, cancellationToken);

    ///<inheritdoc />
    public async Task<PagedResponse<ProductListItemResponseDto>> GetProducts(string language, Guid? categoryId, int page, int pageSize,
        Guid? supplierId, CancellationToken cancellationToken)
    {
        var query = context.Products.AsNoTracking();

        if (categoryId is not null)
            query = query.Where(p => p.CategoryId == categoryId);

        if (supplierId is not null)
            query = query.Where(p => p.SupplierId == supplierId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.IsFeatured)
            .ThenByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductListItemResponseDto(
                p.Id,
                p.CategoryId,
                p.BrandId,
                p.Brand.Name,
                p.ProductTranslations.Where(t => t.Language == language).Select(t => t.Name).FirstOrDefault(),
                p.Status,
                p.IsOrganic,
                p.IsFeatured,
                p.ProductVariants.Where(v => v.IsActive).Min(v => (decimal?)v.Price),
                p.ProductImages.OrderByDescending(i => i.IsPrimary).Select(i => i.FileUrl).FirstOrDefault()))
            .ToListAsync(cancellationToken);

        return new PagedResponse<ProductListItemResponseDto>(items, page, pageSize, totalCount);
    }

    ///<inheritdoc />
    public Task<ProductDetailsResponseDto?> GetProductDetails(Guid productId, string language, CancellationToken cancellationToken)
        => context.Products
            .AsNoTracking()
            .Where(p => p.Id == productId)
            .Select(p => new ProductDetailsResponseDto(
                p.Id,
                p.CategoryId,
                p.BrandId,
                p.Brand.Name,
                language,
                p.ProductTranslations.Where(t => t.Language == language).Select(t => t.Name).FirstOrDefault(),
                p.ProductTranslations.Where(t => t.Language == language).Select(t => t.Description).FirstOrDefault(),
                p.ProductTranslations.Where(t => t.Language == language).Select(t => t.MetaTitle).FirstOrDefault(),
                p.ProductTranslations.Where(t => t.Language == language).Select(t => t.MetaDescription).FirstOrDefault(),
                p.Status,
                p.VatRate,
                p.IsOrganic,
                p.IsFeatured,
                p.PublishedAt,
                p.ProductVariants
                    .OrderBy(v => v.SortOrder)
                    .Select(v => new ProductVariantResponseDto(v.Id, v.Barcode, v.AgeRangeId, v.Size, v.Color, v.Price, v.WeightGrams, v.IsActive,
                        v.SortOrder, v.StockItems.Sum(s => s.QuantityOnHand - s.QuantityReserved)))
                    .ToList(),
                p.ProductImages
                    .OrderByDescending(i => i.IsPrimary)
                    .Select(i => new ProductImageResponseDto(i.Id, i.ProductVariantId, i.FileUrl, i.IsPrimary))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public Task<Guid?> GetProductSupplierId(Guid productId, CancellationToken cancellationToken)
        => context.Products
            .AsNoTracking()
            .Where(p => p.Id == productId)
            .Select(p => p.SupplierId)
            .FirstOrDefaultAsync(cancellationToken);
}
