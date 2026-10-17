using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface ISupplierService
{
    /// <summary>
    /// Creates a Supplier
    /// </summary>
    Task<CreatedResponseDto> CreateSupplier(CreateSupplierRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all Suppliers
    /// </summary>
    Task<List<SupplierResponseDto>> GetSuppliers(CancellationToken cancellationToken);

    /// <summary>
    /// Gets a Supplier by id
    /// </summary>
    Task<SupplierResponseDto> GetSupplierById(Guid supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a Variant the Supplier sells
    /// </summary>
    Task<CreatedResponseDto> AddSupplierProduct(Guid supplierId, CreateSupplierProductRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the Variants a Supplier sells
    /// </summary>
    Task<List<SupplierProductResponseDto>> GetSupplierProducts(Guid supplierId, CancellationToken cancellationToken);
}
