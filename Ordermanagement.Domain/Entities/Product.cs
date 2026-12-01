using Ordermanagement.Domain.Entities;

namespace BabyShop.Domain.Entities;

public class Product
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Category Id
    /// </summary>
    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; }

    /// <summary>
    /// Brand Id
    /// </summary>
    public Guid BrandId { get; private set; }
    public Brand Brand { get; private set; }

    /// <summary>
    /// Supplier Id
    /// </summary>
    public Guid? SupplierId { get; private set; }
    public Supplier? Supplier { get; private set; }

    /// <summary>
    /// Status
    /// </summary>
    public string Status { get; private set; }

    /// <summary>
    /// Vat Rate
    /// </summary>
    public decimal VatRate { get; private set; }

    /// <summary>
    /// Is Organic
    /// </summary>
    public bool IsOrganic { get; private set; }

    /// <summary>
    /// Is Featured
    /// </summary>
    public bool IsFeatured { get; private set; }

    /// <summary>
    /// Published At
    /// </summary>
    public DateTimeOffset? PublishedAt { get; private set; }

    /// <summary>
    /// Created At
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Updated At
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; private set; }

    public ICollection<ProductVariant> ProductVariants { get; private set; } = new List<ProductVariant>();

    public ICollection<ProductImages> ProductImages { get; private set; } = new List<ProductImages>();

    public ICollection<ProductTranslations> ProductTranslations { get; private set; } = new List<ProductTranslations>();

    private Product() { }

    private Product(Guid categoryId, Guid brandId, string status, decimal vatRate, bool isOrganic, bool isFeatured, DateTimeOffset? publishedAt)
    {
        CategoryId = categoryId;
        BrandId = brandId;
        Status = status;
        VatRate = vatRate;
        IsOrganic = isOrganic;
        IsFeatured = isFeatured;
        PublishedAt = publishedAt;
    }

    public static Product Create(Guid categoryId, Guid brandId, string status, decimal vatRate, bool isOrganic, bool isFeatured, DateTimeOffset? publishedAt)
        => new Product(categoryId, brandId, status, vatRate, isOrganic, isFeatured, publishedAt);

    public void Update(Guid categoryId, Guid brandId, string status, decimal vatRate, bool isOrganic, bool isFeatured, DateTimeOffset? publishedAt)
    {
        CategoryId = categoryId;
        BrandId = brandId;
        Status = status;
        VatRate = vatRate;
        IsOrganic = isOrganic;
        IsFeatured = isFeatured;
        PublishedAt = publishedAt;
        Touch();
    }

    public void SetSupplierId(Guid supplierId) => SupplierId = supplierId;

    /// <summary>
    /// Marks the product as changed, e.g. when one of its translations changed
    /// </summary>
    public void Touch() => UpdatedAt = DateTimeOffset.UtcNow;
}