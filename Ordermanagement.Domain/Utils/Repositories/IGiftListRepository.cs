using BabyShop.Domain.Entities;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IGiftListRepository
{
    /// <summary>
    /// Creates a Gift List in database
    /// </summary>
    Task CreateGiftList(GiftList giftList, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a Gift List Item in database
    /// </summary>
    Task CreateGiftListItem(GiftListItem giftListItem, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a User exists
    /// </summary>
    Task<bool> UserExists(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks that the Address belongs to the User
    /// </summary>
    Task<bool> AddressBelongsToUser(Guid addressId, Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a share code is already used
    /// </summary>
    Task<bool> ShareCodeExists(string shareCode, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Gift List exists
    /// </summary>
    Task<bool> GiftListExists(Guid giftListId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Variant exists
    /// </summary>
    Task<bool> VariantExists(Guid productVariantId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a Gift List with its items by id, or null
    /// </summary>
    Task<GiftListResponseDto?> GetGiftListById(Guid giftListId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a Gift List with its items by share code, or null
    /// </summary>
    Task<GiftListResponseDto?> GetGiftListByShareCode(string shareCode, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the Gift Lists of a User
    /// </summary>
    Task<List<GiftListResponseDto>> GetGiftListsForUser(Guid userId, CancellationToken cancellationToken);
}
