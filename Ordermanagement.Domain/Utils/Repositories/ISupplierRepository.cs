using BabyShop.Domain.Entities;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface ISupplierRepository
{
    /// <summary>
    /// Creates a Supplier in database
    /// </summary>
    Task CreateSupplier(Supplier supplier, CancellationToken cancellationToken);

    /// <summary>
    /// Returns all Suppliers that are not deleted, ordered by name
    /// </summary>
    Task<List<SupplierResponseDto>> GetSuppliers(CancellationToken cancellationToken);

    /// <summary>
    /// Returns a Supplier by id, or null
    /// </summary>
    Task<SupplierResponseDto?> GetSupplierById(Guid supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Supplier exists
    /// </summary>
    Task<bool> SupplierExists(Guid supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Variant exists
    /// </summary>
    Task<bool> VariantExists(Guid productVariantId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if the Supplier already sells this Variant
    /// </summary>
    Task<bool> SupplierProductExists(Guid supplierId, Guid productVariantId, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a Supplier Product in database
    /// </summary>
    Task CreateSupplierProduct(SupplierProduct supplierProduct, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the Variants a Supplier sells
    /// </summary>
    Task<List<SupplierProductResponseDto>> GetSupplierProducts(Guid supplierId, CancellationToken cancellationToken);
}
