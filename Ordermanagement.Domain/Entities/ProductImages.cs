namespace BabyShop.Domain.Entities;

public class ProductImages
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Product Id
    /// </summary>
    public Guid ProductId { get; private set; }
    public Product Product { get; private set; }

    /// <summary>
    /// Product Variant Id
    /// </summary>
    public Guid ProductVariantId { get; private set; }
    public ProductVariant ProductVariant { get; private set; }

    /// <summary>
    /// File Url
    /// </summary>
    public string FileUrl { get; private set; }

    /// <summary>
    /// Is Primary
    /// </summary>
    public bool IsPrimary {  get; private set; }

    private ProductImages() { }

    private ProductImages(Guid productId, Guid productVariantId, string fileUrl, bool isPrimary)
    {
        ProductId = productId;
        ProductVariantId = productVariantId;
        FileUrl = fileUrl;
        IsPrimary = isPrimary;
    }

    public static ProductImages Create(Guid productId, Guid productVariantId, string fileUrl, bool isPrimary)
        => new ProductImages(productId, productVariantId, fileUrl, isPrimary);

    public void UnsetPrimary() => IsPrimary = false;
}
