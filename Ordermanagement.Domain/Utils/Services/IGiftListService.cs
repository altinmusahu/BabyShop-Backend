using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IGiftListService
{
    /// <summary>
    /// Creates a Gift List with a new share code
    /// </summary>
    Task<GiftListResponseDto> CreateGiftList(CreateGiftListRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a Gift List by id
    /// </summary>
    Task<GiftListResponseDto> GetGiftListById(Guid giftListId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a shared Gift List by its share code (private lists are not returned)
    /// </summary>
    Task<GiftListResponseDto> GetGiftListByShareCode(string shareCode, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the Gift Lists of a User
    /// </summary>
    Task<List<GiftListResponseDto>> GetGiftListsForUser(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a Variant to a Gift List
    /// </summary>
    Task<CreatedResponseDto> AddItem(Guid giftListId, AddGiftListItemRequestDto requestDto, CancellationToken cancellationToken);
}
