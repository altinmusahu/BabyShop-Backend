using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/purchase-orders")]
public class PurchaseOrdersController(IPurchaseOrderService purchaseOrderService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreatedResponseDto>> CreatePurchaseOrder(CreatePurchaseOrderRequestDto requestDto, CancellationToken cancellationToken)
    {
        var created = await purchaseOrderService.CreatePurchaseOrder(requestDto, cancellationToken);
        return CreatedAtAction(nameof(GetPurchaseOrderById), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<ActionResult<List<PurchaseOrderResponseDto>>> GetPurchaseOrders([FromQuery] Guid? supplierId, [FromQuery] PurchaseOrderStatus? status,
        CancellationToken cancellationToken)
        => await purchaseOrderService.GetPurchaseOrders(supplierId, status, cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PurchaseOrderResponseDto>> GetPurchaseOrderById(Guid id, CancellationToken cancellationToken)
        => await purchaseOrderService.GetPurchaseOrderById(id, cancellationToken);

    /// <summary>
    /// Marks a draft Purchase Order as sent to the Supplier
    /// </summary>
    [HttpPost("{id:guid}/ordered")]
    public async Task<IActionResult> MarkOrdered(Guid id, CancellationToken cancellationToken)
    {
        await purchaseOrderService.MarkOrdered(id, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Receives the goods and adds them to the stock
    /// </summary>
    [HttpPost("{id:guid}/receive")]
    public async Task<IActionResult> Receive(Guid id, [FromQuery] Guid? receivedByUserId, CancellationToken cancellationToken)
    {
        await purchaseOrderService.Receive(id, receivedByUserId, cancellationToken);
        return NoContent();
    }
}
