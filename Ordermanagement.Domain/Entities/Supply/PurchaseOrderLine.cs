namespace BabyShop.Domain.Entities;

public class PurchaseOrderLine
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Purchase Order Id
    /// </summary>
    public Guid PurchaseOrderId { get; private set; }
    public PurchaseOrder PurchaseOrder { get; private set; } = null!;

    /// <summary>
    /// Product Variant Id
    /// </summary>
    public Guid ProductVariantId { get; private set; }
    public ProductVariant ProductVariant { get; private set; } = null!;

    /// <summary>
    /// Quantity Ordered
    /// </summary>
    public int QuantityOrdered { get; private set; }

    /// <summary>
    /// Quantity Received
    /// </summary>
    public int QuantityReceived { get; private set; }

    /// <summary>
    /// Unit Cost
    /// </summary>
    public decimal UnitCost { get; private set; }

    private PurchaseOrderLine() { }

    private PurchaseOrderLine(Guid purchaseOrderId, Guid productVariantId, int quantityOrdered, decimal unitCost)
    {
        PurchaseOrderId = purchaseOrderId;
        ProductVariantId = productVariantId;
        QuantityOrdered = quantityOrdered;
        UnitCost = unitCost;
    }

    public static PurchaseOrderLine Create(Guid purchaseOrderId, Guid productVariantId, int quantityOrdered, decimal unitCost)
        => new PurchaseOrderLine(purchaseOrderId, productVariantId, quantityOrdered, unitCost);

    /// <summary>
    /// Receives what is still missing and returns that quantity
    /// </summary>
    public int ReceiveAll()
    {
        var missing = QuantityOrdered - QuantityReceived;
        QuantityReceived = QuantityOrdered;
        return missing;
    }
}
