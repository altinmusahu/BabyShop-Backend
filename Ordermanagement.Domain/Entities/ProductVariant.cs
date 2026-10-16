namespace BabyShop.Domain.Entities;

public class ProductVariant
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
    /// Barcode
    /// </summary>
    public string Barcode { get; private set; }

    /// <summary>
    /// Age Range Id
    /// </summary>
    public Guid? AgeRangeId { get; private set; }
    public AgeRanges AgeRanges { get; private set; }

    /// <summary>
    /// Size
    /// </summary>
    public string? Size { get; private set; }

    /// <summary>
    /// Color
    /// </summary>
    public string? Color { get; private set; }

    /// <summary>
    /// Price
    /// </summary>
    public decimal Price { get; private set; }

    /// <summary>
    /// Weight Grams
    /// </summary>
    public int? WeightGrams { get; private set; }

    /// <summary>
    /// Is Active
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Sort Order
    /// </summary>
    public int SortOrder { get; private set; }

    /// <summary>
    /// Created At
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Updated At
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; private set; }

    public ICollection<StockItems> StockItems { get; private set; }

    private ProductVariant() { }

    private ProductVariant(Guid productId, string barcode, Guid? ageRangeId, string? size, string? color, decimal price, int? weightGrams, int sortOrder)
    {
        ProductId = productId;
        Barcode = barcode;
        AgeRangeId = ageRangeId;
        Size = size;
        Color = color;
        Price = price;
        WeightGrams = weightGrams;
        SortOrder = sortOrder;
        IsActive = true;
    }

    public static ProductVariant Create(Guid productId, string barcode, Guid? ageRangeId, string? size, string? color, decimal price, int? weightGrams, int sortOrder)
        => new ProductVariant(productId, barcode, ageRangeId, size, color, price, weightGrams, sortOrder);
}