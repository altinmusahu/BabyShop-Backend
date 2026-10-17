using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

/// <summary>
/// Append-only audit of every stock change of a variant
/// </summary>
public class StockMovement
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Product Variant Id
    /// </summary>
    public Guid ProductVariantId { get; private set; }
    public ProductVariant ProductVariant { get; private set; } = null!;

    /// <summary>
    /// Type
    /// </summary>
    public StockMovementType Type { get; private set; }

    /// <summary>
    /// Quantity Change (+ in, - out)
    /// </summary>
    public int QuantityChange { get; private set; }

    /// <summary>
    /// Order Id
    /// </summary>
    public Guid? OrderId { get; private set; }
    public Order? Order { get; private set; }

    /// <summary>
    /// Purchase Order Id
    /// </summary>
    public Guid? PurchaseOrderId { get; private set; }
    public PurchaseOrder? PurchaseOrder { get; private set; }

    /// <summary>
    /// Return Request Id
    /// </summary>
    public Guid? ReturnRequestId { get; private set; }
    public ReturnRequest? ReturnRequest { get; private set; }

    /// <summary>
    /// Note
    /// </summary>
    public string? Note { get; private set; }

    /// <summary>
    /// Created By User Id
    /// </summary>
    public Guid? CreatedByUserId { get; private set; }

    /// <summary>
    /// Created At
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    private StockMovement() { }

    private StockMovement(Guid productVariantId, StockMovementType type, int quantityChange, Guid? orderId, Guid? purchaseOrderId,
        Guid? returnRequestId, string? note, Guid? createdByUserId)
    {
        ProductVariantId = productVariantId;
        Type = type;
        QuantityChange = quantityChange;
        OrderId = orderId;
        PurchaseOrderId = purchaseOrderId;
        ReturnRequestId = returnRequestId;
        Note = note;
        CreatedByUserId = createdByUserId;
    }

    public static StockMovement Create(Guid productVariantId, StockMovementType type, int quantityChange, Guid? orderId, Guid? purchaseOrderId,
        Guid? returnRequestId, string? note, Guid? createdByUserId)
        => new StockMovement(productVariantId, type, quantityChange, orderId, purchaseOrderId, returnRequestId, note, createdByUserId);
}
