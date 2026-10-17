using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(IUserService userService) : ControllerBase
{
    /// <summary>
    /// Registers a new User
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<CreatedResponseDto>> Register(RegisterUserRequestDto requestDto, CancellationToken cancellationToken)
    {
        var created = await userService.Register(requestDto, cancellationToken);
        return CreatedAtAction(nameof(GetUserById), new { id = created.Id }, created);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserResponseDto>> GetUserById(Guid id, CancellationToken cancellationToken)
        => await userService.GetUserById(id, cancellationToken);

    [HttpPost("{id:guid}/addresses")]
    public async Task<ActionResult<CreatedResponseDto>> AddAddress(Guid id, CreateAddressRequestDto requestDto, CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await userService.AddAddress(id, requestDto, cancellationToken));

    [HttpGet("{id:guid}/addresses")]
    public async Task<ActionResult<List<AddressResponseDto>>> GetAddresses(Guid id, CancellationToken cancellationToken)
        => await userService.GetAddresses(id, cancellationToken);

    [HttpPost("{id:guid}/children")]
    public async Task<ActionResult<CreatedResponseDto>> AddChildProfile(Guid id, CreateChildProfileRequestDto requestDto, CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await userService.AddChildProfile(id, requestDto, cancellationToken));

    [HttpGet("{id:guid}/children")]
    public async Task<ActionResult<List<ChildProfileResponseDto>>> GetChildProfiles(Guid id, CancellationToken cancellationToken)
        => await userService.GetChildProfiles(id, cancellationToken);

    [HttpPost("{id:guid}/wishlist")]
    public async Task<IActionResult> AddToWishlist(Guid id, AddWishlistItemRequestDto requestDto, CancellationToken cancellationToken)
    {
        await userService.AddToWishlist(id, requestDto, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}/wishlist/{productId:guid}")]
    public async Task<IActionResult> RemoveFromWishlist(Guid id, Guid productId, CancellationToken cancellationToken)
    {
        await userService.RemoveFromWishlist(id, productId, cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:guid}/wishlist")]
    public async Task<ActionResult<List<WishlistItemResponseDto>>> GetWishlist(Guid id, CancellationToken cancellationToken)
        => await userService.GetWishlist(id, cancellationToken);
}
