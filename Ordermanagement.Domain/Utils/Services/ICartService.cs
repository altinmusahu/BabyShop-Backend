using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface ICartService
{
    /// <summary>
    /// Returns the existing Cart of the User or guest, or creates a new one
    /// </summary>
    Task<CreatedResponseDto> GetOrCreateCart(CreateCartRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the owner of a Cart, or null for a guest cart
    /// </summary>
    Task<Guid?> GetCartOwnerId(Guid cartId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a Cart with product names in a language
    /// </summary>
    Task<CartResponseDto> GetCart(Guid cartId, string language, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a Variant to a Cart (increases the quantity if it is already there)
    /// </summary>
    Task AddItem(Guid cartId, AddCartItemRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Removes an item from a Cart
    /// </summary>
    Task RemoveItem(Guid cartId, Guid cartItemId, CancellationToken cancellationToken);
}
