using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

public class ReturnItem
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Return Request Id
    /// </summary>
    public Guid ReturnRequestId { get; private set; }
    public ReturnRequest ReturnRequest { get; private set; } = null!;

    /// <summary>
    /// Order Item Id
    /// </summary>
    public Guid OrderItemId { get; private set; }
    public OrderItem OrderItem { get; private set; } = null!;

    /// <summary>
    /// Quantity
    /// </summary>
    public int Quantity { get; private set; }

    /// <summary>
    /// Reason
    /// </summary>
    public ReturnReason Reason { get; private set; }

    /// <summary>
    /// Restock (put the item back into stock)
    /// </summary>
    public bool Restock { get; private set; }

    private ReturnItem() { }

    private ReturnItem(Guid returnRequestId, Guid orderItemId, int quantity, ReturnReason reason, bool restock)
    {
        ReturnRequestId = returnRequestId;
        OrderItemId = orderItemId;
        Quantity = quantity;
        Reason = reason;
        Restock = restock;
    }

    public static ReturnItem Create(Guid returnRequestId, Guid orderItemId, int quantity, ReturnReason reason, bool restock)
        => new ReturnItem(returnRequestId, orderItemId, quantity, reason, restock);
}
