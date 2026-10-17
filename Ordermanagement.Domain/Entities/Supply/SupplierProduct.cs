namespace BabyShop.Domain.Entities;

/// <summary>
/// A variant a supplier sells to the shop, with its purchase conditions
/// </summary>
public class SupplierProduct
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Supplier Id
    /// </summary>
    public Guid SupplierId { get; private set; }
    public Supplier Supplier { get; private set; } = null!;

    /// <summary>
    /// Product Variant Id
    /// </summary>
    public Guid ProductVariantId { get; private set; }
    public ProductVariant ProductVariant { get; private set; } = null!;

    /// <summary>
    /// Supplier Sku
    /// </summary>
    public string? SupplierSku { get; private set; }

    /// <summary>
    /// Cost Price
    /// </summary>
    public decimal CostPrice { get; private set; }

    /// <summary>
    /// Currency
    /// </summary>
    public string Currency { get; private set; } = null!;

    /// <summary>
    /// Min Order Quantity
    /// </summary>
    public int MinOrderQuantity { get; private set; }

    /// <summary>
    /// Lead Time Days
    /// </summary>
    public int? LeadTimeDays { get; private set; }

    /// <summary>
    /// Is Preferred supplier for this variant
    /// </summary>
    public bool IsPreferred { get; private set; }

    private SupplierProduct() { }

    private SupplierProduct(Guid supplierId, Guid productVariantId, string? supplierSku, decimal costPrice, string currency, int minOrderQuantity,
        int? leadTimeDays, bool isPreferred)
    {
        SupplierId = supplierId;
        ProductVariantId = productVariantId;
        SupplierSku = supplierSku;
        CostPrice = costPrice;
        Currency = currency;
        MinOrderQuantity = minOrderQuantity;
        LeadTimeDays = leadTimeDays;
        IsPreferred = isPreferred;
    }

    public static SupplierProduct Create(Guid supplierId, Guid productVariantId, string? supplierSku, decimal costPrice, string currency,
        int minOrderQuantity, int? leadTimeDays, bool isPreferred)
        => new SupplierProduct(supplierId, productVariantId, supplierSku, costPrice, currency, minOrderQuantity, leadTimeDays, isPreferred);
}
