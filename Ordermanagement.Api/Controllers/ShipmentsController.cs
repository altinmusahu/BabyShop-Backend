using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/shipments")]
public class ShipmentsController(IShipmentService shipmentService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreatedResponseDto>> CreateShipment(CreateShipmentRequestDto requestDto, CancellationToken cancellationToken)
    {
        var created = await shipmentService.CreateShipment(requestDto, cancellationToken);
        return CreatedAtAction(nameof(GetShipmentById), new { id = created.Id }, created);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ShipmentResponseDto>> GetShipmentById(Guid id, CancellationToken cancellationToken)
        => await shipmentService.GetShipmentById(id, cancellationToken);

    [HttpGet]
    public async Task<ActionResult<List<ShipmentResponseDto>>> GetShipmentsForOrder([FromQuery] Guid orderId, CancellationToken cancellationToken)
        => await shipmentService.GetShipmentsForOrder(orderId, cancellationToken);

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateShipmentStatusRequestDto requestDto, CancellationToken cancellationToken)
    {
        await shipmentService.UpdateStatus(id, requestDto, cancellationToken);
        return NoContent();
    }
}
