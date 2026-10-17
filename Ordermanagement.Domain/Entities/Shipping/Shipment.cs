using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

/// <summary>
/// One parcel of an order
/// </summary>
public class Shipment
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Created At
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Updated At
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; private set; }

    /// <summary>
    /// Order Id
    /// </summary>
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; } = null!;

    /// <summary>
    /// Carrier
    /// </summary>
    public ShippingCarrier Carrier { get; private set; }

    /// <summary>
    /// Tracking Number
    /// </summary>
    public string? TrackingNumber { get; private set; }

    /// <summary>
    /// Tracking Url
    /// </summary>
    public string? TrackingUrl { get; private set; }

    /// <summary>
    /// Status
    /// </summary>
    public ShipmentStatus Status { get; private set; }

    /// <summary>
    /// Shipped At
    /// </summary>
    public DateTimeOffset? ShippedAt { get; private set; }

    /// <summary>
    /// Delivered At
    /// </summary>
    public DateTimeOffset? DeliveredAt { get; private set; }

    public ICollection<ShipmentItem> Items { get; private set; } = new List<ShipmentItem>();

    private Shipment() { }

    private Shipment(Guid orderId, ShippingCarrier carrier, string? trackingNumber, string? trackingUrl)
    {
        OrderId = orderId;
        Carrier = carrier;
        TrackingNumber = trackingNumber;
        TrackingUrl = trackingUrl;
        Status = ShipmentStatus.Pending;
    }

    public static Shipment Create(Guid orderId, ShippingCarrier carrier, string? trackingNumber, string? trackingUrl)
        => new Shipment(orderId, carrier, trackingNumber, trackingUrl);

    public void AddItem(Guid orderItemId, int quantity) => Items.Add(ShipmentItem.Create(Id, orderItemId, quantity));

    public void UpdateStatus(ShipmentStatus status)
    {
        Status = status;

        if (status == ShipmentStatus.Shipped)
            ShippedAt ??= DateTimeOffset.UtcNow;

        if (status == ShipmentStatus.Delivered)
            DeliveredAt ??= DateTimeOffset.UtcNow;
    }
}
