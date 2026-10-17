using BabyShop.Domain.Entities;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface ICartRepository
{
    /// <summary>
    /// Creates a Cart in database
    /// </summary>
    Task CreateCart(Cart cart, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the id of the Cart of a User or guest, or null
    /// </summary>
    Task<Guid?> FindCartId(Guid? userId, Guid? anonymousId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns whether the Cart exists and its owner (null UserId for guest carts)
    /// </summary>
    Task<(bool Found, Guid? UserId)> GetCartOwner(Guid cartId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a tracked Cart with its items for changes, or null
    /// </summary>
    Task<Cart?> GetCartWithItems(Guid cartId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a Cart with product names in a language, or null
    /// </summary>
    Task<CartResponseDto?> GetCart(Guid cartId, string language, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Variant exists and is active
    /// </summary>
    Task<bool> VariantIsActive(Guid productVariantId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Gift List Item exists
    /// </summary>
    Task<bool> GiftListItemExists(Guid giftListItemId, CancellationToken cancellationToken);

    /// <summary>
    /// Removes an item from its Cart. Does not save
    /// </summary>
    void RemoveItem(CartItem cartItem);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);
}
