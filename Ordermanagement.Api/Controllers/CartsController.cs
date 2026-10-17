using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/carts")]
public class CartsController(ICartService cartService) : ControllerBase
{
    /// <summary>
    /// Returns the Cart of the User or guest, creating it if needed
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<CreatedResponseDto>> GetOrCreateCart(CreateCartRequestDto requestDto, CancellationToken cancellationToken)
        => await cartService.GetOrCreateCart(requestDto, cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CartResponseDto>> GetCart(Guid id, [FromQuery] string language, CancellationToken cancellationToken)
        => await cartService.GetCart(id, language, cancellationToken);

    [HttpPost("{id:guid}/items")]
    public async Task<IActionResult> AddItem(Guid id, AddCartItemRequestDto requestDto, CancellationToken cancellationToken)
    {
        await cartService.AddItem(id, requestDto, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}/items/{itemId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid id, Guid itemId, CancellationToken cancellationToken)
    {
        await cartService.RemoveItem(id, itemId, cancellationToken);
        return NoContent();
    }
}
