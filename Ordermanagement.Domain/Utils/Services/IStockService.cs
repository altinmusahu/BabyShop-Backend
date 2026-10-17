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
}
