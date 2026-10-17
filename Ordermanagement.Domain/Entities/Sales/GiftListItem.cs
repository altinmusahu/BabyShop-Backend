namespace BabyShop.Domain.Entities;

public class GiftListItem
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gift List Id
    /// </summary>
    public Guid GiftListId { get; private set; }
    public GiftList GiftList { get; private set; } = null!;

    /// <summary>
    /// Product Variant Id
    /// </summary>
    public Guid ProductVariantId { get; private set; }
    public ProductVariant ProductVariant { get; private set; } = null!;

    /// <summary>
    /// Quantity Wanted
    /// </summary>
    public int QuantityWanted { get; private set; }

    /// <summary>
    /// Quantity Purchased
    /// </summary>
    public int QuantityPurchased { get; private set; }

    /// <summary>
    /// Priority
    /// </summary>
    public int Priority { get; private set; }

    /// <summary>
    /// Note
    /// </summary>
    public string? Note { get; private set; }

    private GiftListItem() { }

    private GiftListItem(Guid giftListId, Guid productVariantId, int quantityWanted, int priority, string? note)
    {
        GiftListId = giftListId;
        ProductVariantId = productVariantId;
        QuantityWanted = quantityWanted;
        Priority = priority;
        Note = note;
    }

    public static GiftListItem Create(Guid giftListId, Guid productVariantId, int quantityWanted, int priority, string? note)
        => new GiftListItem(giftListId, productVariantId, quantityWanted, priority, note);

    public void RegisterPurchase(int quantity) => QuantityPurchased += quantity;
}
