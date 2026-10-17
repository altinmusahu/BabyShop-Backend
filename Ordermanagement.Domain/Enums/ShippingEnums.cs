namespace BabyShop.Domain.Enums;

public enum ShippingCarrier
{
    SwissPost,
    Dhl,
    Dpd,
    Pickup
}

public enum ShipmentStatus
{
    Pending,
    Shipped,
    InTransit,
    Delivered,
    Returned
}
