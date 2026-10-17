using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IPurchaseOrderRepository
{
    /// <summary>
    /// Creates a Purchase Order (with its lines) in database
    /// </summary>
    Task CreatePurchaseOrder(PurchaseOrder purchaseOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Supplier exists
    /// </summary>
    Task<bool> SupplierExists(Guid supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns which of the given Variant ids exist
    /// </summary>
    Task<List<Guid>> GetExistingVariantIds(List<Guid> productVariantIds, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a tracked Purchase Order with its lines for changes, or null
    /// </summary>
    Task<PurchaseOrder?> GetPurchaseOrderWithLines(Guid purchaseOrderId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a Purchase Order by id, or null
    /// </summary>
    Task<PurchaseOrderResponseDto?> GetPurchaseOrderById(Guid purchaseOrderId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns Purchase Orders, filtered by Supplier and/or Status, newest first
    /// </summary>
    Task<List<PurchaseOrderResponseDto>> GetPurchaseOrders(Guid? supplierId, PurchaseOrderStatus? status, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);
}
