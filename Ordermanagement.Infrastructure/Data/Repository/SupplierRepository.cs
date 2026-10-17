using BabyShop.Domain.Entities;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class SupplierRepository(BabyShopDbContext context) : ISupplierRepository
{
    ///<inheritdoc />
    public async Task CreateSupplier(Supplier supplier, CancellationToken cancellationToken)
    {
        await context.Suppliers.AddAsync(supplier, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<List<SupplierResponseDto>> GetSuppliers(CancellationToken cancellationToken)
        => context.Suppliers
            .AsNoTracking()
            .Where(s => !s.IsDeleted)
            .OrderBy(s => s.Name)
            .Select(s => new SupplierResponseDto(s.Id, s.Name, s.ContactName, s.Email, s.PhoneNumber, s.Website, s.VatNumber, s.CountryCode,
                s.Currency, s.PaymentTermsDays, s.DefaultLeadTimeDays, s.IsActive))
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task<SupplierResponseDto?> GetSupplierById(Guid supplierId, CancellationToken cancellationToken)
        => context.Suppliers
            .AsNoTracking()
            .Where(s => s.Id == supplierId && !s.IsDeleted)
            .Select(s => new SupplierResponseDto(s.Id, s.Name, s.ContactName, s.Email, s.PhoneNumber, s.Website, s.VatNumber, s.CountryCode,
                s.Currency, s.PaymentTermsDays, s.DefaultLeadTimeDays, s.IsActive))
            .FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public Task<bool> SupplierExists(Guid supplierId, CancellationToken cancellationToken)
        => context.Suppliers.AnyAsync(s => s.Id == supplierId && !s.IsDeleted, cancellationToken);

    ///<inheritdoc />
    public Task<bool> VariantExists(Guid productVariantId, CancellationToken cancellationToken)
        => context.ProductVariants.AnyAsync(v => v.Id == productVariantId, cancellationToken);

    ///<inheritdoc />
    public Task<bool> SupplierProductExists(Guid supplierId, Guid productVariantId, CancellationToken cancellationToken)
        => context.SupplierProducts.AnyAsync(sp => sp.SupplierId == supplierId && sp.ProductVariantId == productVariantId, cancellationToken);

    ///<inheritdoc />
    public async Task CreateSupplierProduct(SupplierProduct supplierProduct, CancellationToken cancellationToken)
    {
        await context.SupplierProducts.AddAsync(supplierProduct, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<List<SupplierProductResponseDto>> GetSupplierProducts(Guid supplierId, CancellationToken cancellationToken)
        => context.SupplierProducts
            .AsNoTracking()
            .Where(sp => sp.SupplierId == supplierId)
            .Select(sp => new SupplierProductResponseDto(sp.Id, sp.SupplierId, sp.ProductVariantId, sp.SupplierSku, sp.CostPrice, sp.Currency,
                sp.MinOrderQuantity, sp.LeadTimeDays, sp.IsPreferred))
            .ToListAsync(cancellationToken);
}
