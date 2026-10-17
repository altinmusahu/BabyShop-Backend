namespace BabyShop.Domain.Entities;

public class OrderItem
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Order Id
    /// </summary>
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; } = null!;

    /// <summary>
    /// Product Variant Id (null if the variant was removed later)
    /// </summary>
    public Guid? ProductVariantId { get; private set; }
    public ProductVariant? ProductVariant { get; private set; }

    /// <summary>
    /// Product Name (copied at checkout)
    /// </summary>
    public string ProductName { get; private set; } = null!;

    /// <summary>
    /// Variant Name (copied at checkout, e.g. "3-6 months / Blue")
    /// </summary>
    public string? VariantName { get; private set; }

    /// <summary>
    /// Sku (copied at checkout)
    /// </summary>
    public string Sku { get; private set; } = null!;

    /// <summary>
    /// Image Url (copied at checkout)
    /// </summary>
    public string? ImageUrl { get; private set; }

    /// <summary>
    /// Unit Price
    /// </summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>
    /// Quantity
    /// </summary>
    public int Quantity { get; private set; }

    /// <summary>
    /// Discount Amount
    /// </summary>
    public decimal DiscountAmount { get; private set; }

    /// <summary>
    /// Vat Rate
    /// </summary>
    public decimal VatRate { get; private set; }

    /// <summary>
    /// Tax Amount
    /// </summary>
    public decimal TaxAmount { get; private set; }

    /// <summary>
    /// Line Total
    /// </summary>
    public decimal LineTotal { get; private set; }

    /// <summary>
    /// Gift List Item Id
    /// </summary>
    public Guid? GiftListItemId { get; private set; }
    public GiftListItem? GiftListItem { get; private set; }

    private OrderItem() { }

    private OrderItem(Guid orderId, Guid? productVariantId, string productName, string? variantName, string sku, string? imageUrl,
        decimal unitPrice, int quantity, decimal discountAmount, decimal vatRate, decimal taxAmount, decimal lineTotal, Guid? giftListItemId)
    {
        OrderId = orderId;
        ProductVariantId = productVariantId;
        ProductName = productName;
        VariantName = variantName;
        Sku = sku;
        ImageUrl = imageUrl;
        UnitPrice = unitPrice;
        Quantity = quantity;
        DiscountAmount = discountAmount;
        VatRate = vatRate;
        TaxAmount = taxAmount;
        LineTotal = lineTotal;
        GiftListItemId = giftListItemId;
    }

    public static OrderItem Create(Guid orderId, Guid? productVariantId, string productName, string? variantName, string sku, string? imageUrl,
        decimal unitPrice, int quantity, decimal discountAmount, decimal vatRate, decimal taxAmount, decimal lineTotal, Guid? giftListItemId)
        => new OrderItem(orderId, productVariantId, productName, variantName, sku, imageUrl, unitPrice, quantity, discountAmount, vatRate,
            taxAmount, lineTotal, giftListItemId);
}
