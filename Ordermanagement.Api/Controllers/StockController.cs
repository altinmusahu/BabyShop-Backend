using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/variants/{variantId:guid}/stock")]
public class StockController(IStockService stockService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<StockResponseDto>> GetStock(Guid variantId, CancellationToken cancellationToken)
        => await stockService.GetStock(variantId, cancellationToken);

    /// <summary>
    /// Changes the stock by hand (e.g. inventory count, damaged goods)
    /// </summary>
    [HttpPost("adjustments")]
    public async Task<ActionResult<StockResponseDto>> AdjustStock(Guid variantId, AdjustStockRequestDto requestDto, CancellationToken cancellationToken)
        => await stockService.AdjustStock(variantId, requestDto, cancellationToken);

    [HttpGet("movements")]
    public async Task<ActionResult<List<StockMovementResponseDto>>> GetMovements(Guid variantId, CancellationToken cancellationToken)
        => await stockService.GetMovements(variantId, cancellationToken);
}
