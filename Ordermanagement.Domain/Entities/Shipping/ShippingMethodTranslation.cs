namespace BabyShop.Domain.Entities;

public class ShippingMethodTranslation
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Shipping Method Id
    /// </summary>
    public Guid ShippingMethodId { get; private set; }
    public ShippingMethod ShippingMethod { get; private set; } = null!;

    /// <summary>
    /// Language
    /// </summary>
    public string Language { get; private set; } = null!;

    /// <summary>
    /// Name
    /// </summary>
    public string Name { get; private set; } = null!;

    /// <summary>
    /// Description
    /// </summary>
    public string? Description { get; private set; }

    private ShippingMethodTranslation() { }

    private ShippingMethodTranslation(Guid shippingMethodId, string language, string name, string? description)
    {
        ShippingMethodId = shippingMethodId;
        Language = language;
        Name = name;
        Description = description;
    }

    public static ShippingMethodTranslation Create(Guid shippingMethodId, string language, string name, string? description)
        => new ShippingMethodTranslation(shippingMethodId, language, name, description);
}
