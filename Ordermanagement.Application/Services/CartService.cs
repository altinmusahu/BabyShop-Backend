using BabyShop.Domain.Entities;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class CartService(ICartRepository repository) : ICartService
{
    private static readonly TimeSpan GuestCartLifetime = TimeSpan.FromDays(30);

    ///<inheritdoc />
    public async Task<CreatedResponseDto> GetOrCreateCart(CreateCartRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.UserId is null && requestDto.AnonymousId is null)
            throw new BusinessRuleException("A cart needs a UserId or an AnonymousId.");

        var existingCartId = await repository.FindCartId(requestDto.UserId, requestDto.AnonymousId, cancellationToken);

        if (existingCartId is not null)
            return new CreatedResponseDto(existingCartId.Value);

        DateTimeOffset? expiresAt = requestDto.UserId is null ? DateTimeOffset.UtcNow.Add(GuestCartLifetime) : null;
        var cart = Cart.Create(requestDto.UserId, requestDto.UserId is null ? requestDto.AnonymousId : null, expiresAt);

        await repository.CreateCart(cart, cancellationToken);

        return new CreatedResponseDto(cart.Id);
    }

    ///<inheritdoc />
    public async Task<Guid?> GetCartOwnerId(Guid cartId, CancellationToken cancellationToken)
    {
        var (found, userId) = await repository.GetCartOwner(cartId, cancellationToken);

        return found ? userId : throw new NotFoundException(nameof(Cart), cartId);
    }

    ///<inheritdoc />
    public async Task<CartResponseDto> GetCart(Guid cartId, string language, CancellationToken cancellationToken)
        => await repository.GetCart(cartId, language, cancellationToken) ?? throw new NotFoundException(nameof(Cart), cartId);

    ///<inheritdoc />
    public async Task AddItem(Guid cartId, AddCartItemRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.Quantity <= 0)
            throw new BusinessRuleException("Quantity must be above 0.");

        var cart = await repository.GetCartWithItems(cartId, cancellationToken) ?? throw new NotFoundException(nameof(Cart), cartId);

        if (!await repository.VariantIsActive(requestDto.ProductVariantId, cancellationToken))
            throw new BusinessRuleException("This variant does not exist or is not for sale.");

        if (requestDto.GiftListItemId is not null && !await repository.GiftListItemExists(requestDto.GiftListItemId.Value, cancellationToken))
            throw new NotFoundException(nameof(GiftListItem), requestDto.GiftListItemId.Value);

        var existing = cart.Items.FirstOrDefault(i => i.ProductVariantId == requestDto.ProductVariantId && i.GiftListItemId == requestDto.GiftListItemId);

        if (existing is not null)
            existing.IncreaseQuantity(requestDto.Quantity);
        else
            cart.Items.Add(CartItem.Create(cart.Id, requestDto.ProductVariantId, requestDto.Quantity, requestDto.GiftListItemId));

        await repository.SaveChanges(cancellationToken);
    }

    ///<inheritdoc />
    public async Task RemoveItem(Guid cartId, Guid cartItemId, CancellationToken cancellationToken)
    {
        var cart = await repository.GetCartWithItems(cartId, cancellationToken) ?? throw new NotFoundException(nameof(Cart), cartId);

        var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId) ?? throw new NotFoundException(nameof(CartItem), cartItemId);

        repository.RemoveItem(item);

        await repository.SaveChanges(cancellationToken);
    }
}
