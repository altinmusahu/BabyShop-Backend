using BabyShop.Domain.Enums;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IStockRepository
{
    /// <summary>
    /// Changes the stock of a Variant and records a Stock Movement. Does not save; call SaveChanges
    /// (so callers like orders and returns can save everything in one transaction)
    /// </summary>
    Task AdjustStock(Guid productVariantId, int quantityChange, StockMovementType type, Guid? orderId, Guid? purchaseOrderId,
        Guid? returnRequestId, string? note, Guid? createdByUserId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Variant exists
    /// </summary>
    Task<bool> VariantExists(Guid productVariantId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the stock of a Variant, or null if it has no stock row yet
    /// </summary>
    Task<StockResponseDto?> GetStock(Guid productVariantId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the Stock Movements of a Variant, newest first
    /// </summary>
    Task<List<StockMovementResponseDto>> GetMovements(Guid productVariantId, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);
}
