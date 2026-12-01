using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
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
    /// Returns one page of all Variants with their stock, filtered, searched and sorted in the database.
    /// Variants without a stock row are listed with 0 on hand, 0 reserved and reorder level 0
    /// </summary>
    /// <param name="language">Language of the product name</param>
    /// <param name="view">"tous" (all), "bas" (available &lt;= reorder level) or "epuises" (available &lt;= 0)</param>
    /// <param name="search">Case-insensitive search on the barcode or the product name, optional</param>
    /// <param name="sort">"product|available|reorder" + "-asc|-desc"; anything else sorts by available ascending, then product name</param>
    /// <param name="page">Page, starting at 1</param>
    /// <param name="pageSize">Page size</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    Task<PagedResponse<StockListItemResponseDto>> GetStockList(string language, string view, string? search, string? sort, int page, int pageSize,
        Guid? supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);

    /// <summary>
    /// The supplier of a variant's Product, or null when it has none or the variant does not exist
    /// </summary>
    Task<Guid?> GetVariantSupplierId(Guid productVariantId, CancellationToken cancellationToken);
}
