using BabyShop.Domain.Pagination;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IStockService
{
    /// <summary>
    /// Gets the stock of a Variant
    /// </summary>
    Task<StockResponseDto> GetStock(Guid productVariantId, CancellationToken cancellationToken);

    /// <summary>
    /// Changes the stock of a Variant by hand and records the movement
    /// </summary>
    Task<StockResponseDto> AdjustStock(Guid productVariantId, AdjustStockRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the Stock Movements of a Variant
    /// </summary>
    Task<List<StockMovementResponseDto>> GetMovements(Guid productVariantId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one page of all Variants with their stock for the admin stock list
    /// </summary>
    /// <param name="language">Language of the product name</param>
    /// <param name="view">"tous" (all), "bas" (available &lt;= reorder level) or "epuises" (available &lt;= 0)</param>
    /// <param name="search">Case-insensitive search on the barcode or the product name, optional</param>
    /// <param name="sort">"product|available|reorder" + "-asc|-desc", optional</param>
    /// <param name="page">Page, starting at 1</param>
    /// <param name="pageSize">Page size, 1 to 100</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns><seealso cref="PagedResponse{T}"/> of <seealso cref="StockListItemResponseDto"/></returns>
    Task<PagedResponse<StockListItemResponseDto>> GetStockList(string language, string view, string? search, string? sort, int page, int pageSize,
        Guid? supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// The supplier of a variant's Product, or null when it has none or the variant does not exist
    /// </summary>
    Task<Guid?> GetVariantSupplierId(Guid productVariantId, CancellationToken cancellationToken);
}
