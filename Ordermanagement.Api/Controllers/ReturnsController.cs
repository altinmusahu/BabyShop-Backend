using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/returns")]
public class ReturnsController(IReturnService returnService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreatedResponseDto>> CreateReturn(CreateReturnRequestDto requestDto, CancellationToken cancellationToken)
    {
        var created = await returnService.CreateReturn(requestDto, cancellationToken);
        return CreatedAtAction(nameof(GetReturnById), new { id = created.Id }, created);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ReturnRequestResponseDto>> GetReturnById(Guid id, CancellationToken cancellationToken)
        => await returnService.GetReturnById(id, cancellationToken);

    [HttpGet]
    public async Task<ActionResult<List<ReturnRequestResponseDto>>> GetReturnsForOrder([FromQuery] Guid orderId, CancellationToken cancellationToken)
        => await returnService.GetReturnsForOrder(orderId, cancellationToken);

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateReturnStatusRequestDto requestDto, CancellationToken cancellationToken)
    {
        await returnService.UpdateStatus(id, requestDto, cancellationToken);
        return NoContent();
    }
}
