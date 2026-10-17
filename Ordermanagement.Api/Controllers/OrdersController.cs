using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    /// <summary>
    /// Checkout: places an Order from a Cart
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<OrderResponseDto>> PlaceOrder(PlaceOrderRequestDto requestDto, CancellationToken cancellationToken)
    {
        var order = await orderService.PlaceOrder(requestDto, cancellationToken);
        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderResponseDto>> GetOrderById(Guid id, CancellationToken cancellationToken)
        => await orderService.GetOrderById(id, cancellationToken);

    /// <summary>
    /// Gets Orders, e.g. ?userId=... for "my orders" or ?status=Placed for the back office
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResponse<OrderListItemResponseDto>>> GetOrders([FromQuery] Guid? userId, [FromQuery] OrderStatus? status,
        CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => await orderService.GetOrders(userId, status, page, pageSize, cancellationToken);

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, ChangeOrderStatusRequestDto requestDto, CancellationToken cancellationToken)
    {
        await orderService.ChangeStatus(id, requestDto, cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:guid}/history")]
    public async Task<ActionResult<List<OrderStatusHistoryResponseDto>>> GetStatusHistory(Guid id, CancellationToken cancellationToken)
        => await orderService.GetStatusHistory(id, cancellationToken);
}
