using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

public class ShippingMethod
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
    /// Code
    /// </summary>
    public string Code { get; private set; } = null!;

    /// <summary>
    /// Carrier
    /// </summary>
    public ShippingCarrier Carrier { get; private set; }

    /// <summary>
    /// Price
    /// </summary>
    public decimal Price { get; private set; }

    /// <summary>
    /// Free Shipping Threshold (order amount from which shipping is free)
    /// </summary>
    public decimal? FreeShippingThreshold { get; private set; }

    /// <summary>
    /// Min Delivery Days
    /// </summary>
    public int MinDeliveryDays { get; private set; }

    /// <summary>
    /// Max Delivery Days
    /// </summary>
    public int MaxDeliveryDays { get; private set; }

    /// <summary>
    /// Is Active
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Sort Order
    /// </summary>
    public int SortOrder { get; private set; }

    public ICollection<ShippingMethodTranslation> Translations { get; private set; } = new List<ShippingMethodTranslation>();

    private ShippingMethod() { }

    private ShippingMethod(string code, ShippingCarrier carrier, decimal price, decimal? freeShippingThreshold, int minDeliveryDays,
        int maxDeliveryDays, int sortOrder)
    {
        Code = code;
        Carrier = carrier;
        Price = price;
        FreeShippingThreshold = freeShippingThreshold;
        MinDeliveryDays = minDeliveryDays;
        MaxDeliveryDays = maxDeliveryDays;
        SortOrder = sortOrder;
        IsActive = true;
    }

    public static ShippingMethod Create(string code, ShippingCarrier carrier, decimal price, decimal? freeShippingThreshold, int minDeliveryDays,
        int maxDeliveryDays, int sortOrder)
        => new ShippingMethod(code, carrier, price, freeShippingThreshold, minDeliveryDays, maxDeliveryDays, sortOrder);

    public void AddTranslation(string language, string name, string? description)
        => Translations.Add(ShippingMethodTranslation.Create(Id, language, name, description));

    /// <summary>
    /// Shipping price for an order subtotal (free from the threshold on)
    /// </summary>
    public decimal PriceFor(decimal subtotal)
        => FreeShippingThreshold is not null && subtotal >= FreeShippingThreshold ? 0 : Price;
}
