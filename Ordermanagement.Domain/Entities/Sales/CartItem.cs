namespace BabyShop.Domain.Entities;

public class CartItem
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Cart Id
    /// </summary>
    public Guid CartId { get; private set; }
    public Cart Cart { get; private set; } = null!;

    /// <summary>
    /// Product Variant Id
    /// </summary>
    public Guid ProductVariantId { get; private set; }
    public ProductVariant ProductVariant { get; private set; } = null!;

    /// <summary>
    /// Quantity
    /// </summary>
    public int Quantity { get; private set; }

    /// <summary>
    /// Gift List Item Id (set when bought for someone's gift list)
    /// </summary>
    public Guid? GiftListItemId { get; private set; }
    public GiftListItem? GiftListItem { get; private set; }

    /// <summary>
    /// Added At
    /// </summary>
    public DateTimeOffset AddedAt { get; private set; }

    private CartItem() { }

    private CartItem(Guid cartId, Guid productVariantId, int quantity, Guid? giftListItemId)
    {
        CartId = cartId;
        ProductVariantId = productVariantId;
        Quantity = quantity;
        GiftListItemId = giftListItemId;
    }

    public static CartItem Create(Guid cartId, Guid productVariantId, int quantity, Guid? giftListItemId)
        => new CartItem(cartId, productVariantId, quantity, giftListItemId);

    public void IncreaseQuantity(int quantity) => Quantity += quantity;
}
