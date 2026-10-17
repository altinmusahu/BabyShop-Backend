using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/gift-lists")]
public class GiftListsController(IGiftListService giftListService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<GiftListResponseDto>> CreateGiftList(CreateGiftListRequestDto requestDto, CancellationToken cancellationToken)
    {
        var giftList = await giftListService.CreateGiftList(requestDto, cancellationToken);
        return CreatedAtAction(nameof(GetGiftListById), new { id = giftList.Id }, giftList);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GiftListResponseDto>> GetGiftListById(Guid id, CancellationToken cancellationToken)
        => await giftListService.GetGiftListById(id, cancellationToken);

    /// <summary>
    /// Opens a shared Gift List from its link
    /// </summary>
    [HttpGet("shared/{shareCode}")]
    public async Task<ActionResult<GiftListResponseDto>> GetGiftListByShareCode(string shareCode, CancellationToken cancellationToken)
        => await giftListService.GetGiftListByShareCode(shareCode, cancellationToken);

    [HttpGet]
    public async Task<ActionResult<List<GiftListResponseDto>>> GetGiftListsForUser([FromQuery] Guid userId, CancellationToken cancellationToken)
        => await giftListService.GetGiftListsForUser(userId, cancellationToken);

    [HttpPost("{id:guid}/items")]
    public async Task<ActionResult<CreatedResponseDto>> AddItem(Guid id, AddGiftListItemRequestDto requestDto, CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await giftListService.AddItem(id, requestDto, cancellationToken));
}
