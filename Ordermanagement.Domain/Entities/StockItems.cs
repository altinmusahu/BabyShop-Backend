namespace BabyShop.Domain.Entities;

public class StockItems
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Product Variant Id
    /// </summary>
    public Guid ProductVariantId { get; private set; }
    public ProductVariant ProductVariant { get; private set; }

    /// <summary>
    /// Quantity On Hand
    /// </summary>
    public int QuantityOnHand { get; private set; }

    /// <summary>
    /// Quantity Reserved
    /// </summary>
    public int QuantityReserved { get; private set; }

    /// <summary>
    /// Reorder Level
    /// </summary>
    public int ReorderLevel { get; private set; }

    private StockItems() { } 

    private StockItems(Guid productVariantId, int quantityOnHand, int quantityReserved, int reorderLevel)
    {
        ProductVariantId = productVariantId;
        QuantityOnHand = quantityOnHand;
        QuantityReserved = quantityReserved;
        ReorderLevel = reorderLevel;
    }

    public static StockItems Create(Guid productVariantId, int quantityOnHand, int quantityReserved, int reorderLevel)
        => new StockItems(productVariantId, quantityOnHand, quantityReserved, reorderLevel);
}
