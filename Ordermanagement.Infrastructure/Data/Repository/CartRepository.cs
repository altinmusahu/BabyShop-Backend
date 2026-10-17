using BabyShop.Domain.Entities;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class CartRepository(BabyShopDbContext context) : ICartRepository
{
    ///<inheritdoc />
    public async Task CreateCart(Cart cart, CancellationToken cancellationToken)
    {
        await context.Carts.AddAsync(cart, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<Guid?> FindCartId(Guid? userId, Guid? anonymousId, CancellationToken cancellationToken)
    {
        var query = userId is not null
            ? context.Carts.Where(c => c.UserId == userId)
            : context.Carts.Where(c => c.AnonymousId == anonymousId);

        return query
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => (Guid?)c.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    ///<inheritdoc />
    public async Task<(bool Found, Guid? UserId)> GetCartOwner(Guid cartId, CancellationToken cancellationToken)
    {
        var cart = await context.Carts
            .Where(c => c.Id == cartId)
            .Select(c => new { c.UserId })
            .FirstOrDefaultAsync(cancellationToken);

        return cart is null ? (false, null) : (true, cart.UserId);
    }

    ///<inheritdoc />
    public Task<Cart?> GetCartWithItems(Guid cartId, CancellationToken cancellationToken)
        => context.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == cartId, cancellationToken);

    ///<inheritdoc />
    public async Task<CartResponseDto?> GetCart(Guid cartId, string language, CancellationToken cancellationToken)
    {
        var cart = await context.Carts
            .AsNoTracking()
            .Where(c => c.Id == cartId)
            .Select(c => new
            {
                c.Id,
                c.UserId,
                c.AnonymousId,
                Items = c.Items
                    .OrderBy(i => i.AddedAt)
                    .Select(i => new CartItemResponseDto(
                        i.Id,
                        i.ProductVariantId,
                        i.ProductVariant.ProductId,
                        i.ProductVariant.Product.ProductTranslations.Where(t => t.Language == language).Select(t => t.Name).FirstOrDefault(),
                        i.ProductVariant.Size,
                        i.ProductVariant.Color,
                        i.ProductVariant.Price,
                        i.Quantity,
                        i.ProductVariant.Price * i.Quantity,
                        i.GiftListItemId))
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        return cart is null
            ? null
            : new CartResponseDto(cart.Id, cart.UserId, cart.AnonymousId, cart.Items, cart.Items.Sum(i => i.LineTotal));
    }

    ///<inheritdoc />
    public Task<bool> VariantIsActive(Guid productVariantId, CancellationToken cancellationToken)
        => context.ProductVariants.AnyAsync(v => v.Id == productVariantId && v.IsActive, cancellationToken);

    ///<inheritdoc />
    public Task<bool> GiftListItemExists(Guid giftListItemId, CancellationToken cancellationToken)
        => context.GiftListItems.AnyAsync(g => g.Id == giftListItemId, cancellationToken);

    ///<inheritdoc />
    public void RemoveItem(CartItem cartItem) => context.CartItems.Remove(cartItem);

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
