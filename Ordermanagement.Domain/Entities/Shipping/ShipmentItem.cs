namespace BabyShop.Domain.Entities;

public class ShipmentItem
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Shipment Id
    /// </summary>
    public Guid ShipmentId { get; private set; }
    public Shipment Shipment { get; private set; } = null!;

    /// <summary>
    /// Order Item Id
    /// </summary>
    public Guid OrderItemId { get; private set; }
    public OrderItem OrderItem { get; private set; } = null!;

    /// <summary>
    /// Quantity
    /// </summary>
    public int Quantity { get; private set; }

    private ShipmentItem() { }

    private ShipmentItem(Guid shipmentId, Guid orderItemId, int quantity)
    {
        ShipmentId = shipmentId;
        OrderItemId = orderItemId;
        Quantity = quantity;
    }

    public static ShipmentItem Create(Guid shipmentId, Guid orderItemId, int quantity) => new ShipmentItem(shipmentId, orderItemId, quantity);
}
