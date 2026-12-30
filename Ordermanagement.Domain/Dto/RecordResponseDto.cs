using BabyShop.Domain.Enums;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Domain.Dto;

public class RecordResponseDto
{
    /// <summary>
    /// Represents the id of a created record
    /// </summary>
    public record CreatedResponseDto(Guid Id);

    /// <summary>
    /// Represents an Uploaded File Response
    /// </summary>
    /// <param name="Key">Key to store in the database (e.g. UserDocument.StorageKey)</param>
    /// <param name="Url">Permanent url to store as FileUrl/LogoUrl, null for private files</param>
    public record UploadedFileResponseDto(string Key, string? Url, string ContentType, long SizeBytes);

    /// <summary>
    /// Represents Category Translations Responses
    /// </summary>
    /// <param name="CategoryTranslationId">Category Translation Id</param>
    /// <param name="CategoryId">Category Id</param>
    /// <param name="Language">Language</param>
    /// <param name="Name">Name</param>
    /// <param name="Description">Description</param>
    /// <param name="MetaTitle">Meta Title</param>
    /// <param name="MetaDescription">Meta Description</param>
    public record CategoryTanslationsResponseDto(Guid CategoryTranslationId, Guid CategoryId, string Language, string Name, string? Description, string? MetaTitle, string? MetaDescription);

    /// <summary>
    /// Represents Brand Response
    /// </summary>
    public record BrandResponseDto(Guid Id, string Name, string Slug, string? LogoUrl, bool IsActive);

    /// <summary>
    /// Represents Age Range Response
    /// </summary>
    public record AgeRangeResponseDto(Guid Id, string Code, string? Label, int MinMonths, int MaxMonths, string? SizeLabel, int SortOrder);

    /// <summary>
    /// Represents a Product in a list (one language)
    /// </summary>
    public record ProductListItemResponseDto(Guid ProductId, Guid CategoryId, Guid BrandId, string BrandName, string? Name, string Status,
        bool IsOrganic, bool IsFeatured, decimal? FromPrice, string? PrimaryImageUrl);

    /// <summary>
    /// Represents a Product with its variants and images (one language)
    /// </summary>
    public record ProductDetailsResponseDto(Guid ProductId, Guid CategoryId, Guid BrandId, string BrandName, string Language, string? Name,
        string? Description, string? MetaTitle, string? MetaDescription, string Status, decimal VatRate, bool IsOrganic, bool IsFeatured,
        DateTimeOffset? PublishedAt, List<ProductVariantResponseDto> Variants, List<ProductImageResponseDto> Images);

    /// <summary>
    /// Represents Product Variant Response. Available = on hand - reserved
    /// </summary>
    public record ProductVariantResponseDto(Guid Id, string Barcode, Guid? AgeRangeId, string? Size, string? Color, decimal Price, int? WeightGrams,
        bool IsActive, int SortOrder, int Available);

    /// <summary>
    /// Represents Product Image Response
    /// </summary>
    public record ProductImageResponseDto(Guid Id, Guid ProductVariantId, string FileUrl, bool IsPrimary);

    /// <summary>
    /// Represents the Stock of a Variant
    /// </summary>
    public record StockResponseDto(Guid ProductVariantId, int QuantityOnHand, int QuantityReserved, int Available, int ReorderLevel);

    /// <summary>
    /// Represents one Variant in the stock list. ProductName is null when the product has no translation in the language.
    /// Available = on hand - reserved
    /// </summary>
    public record StockListItemResponseDto(Guid VariantId, Guid ProductId, string? ProductName, string Barcode, string? Size, string? Color,
        int QuantityOnHand, int QuantityReserved, int Available, int ReorderLevel);

    /// <summary>
    /// Represents Stock Movement Response
    /// </summary>
    public record StockMovementResponseDto(Guid Id, Guid ProductVariantId, StockMovementType Type, int QuantityChange, Guid? OrderId,
        Guid? PurchaseOrderId, Guid? ReturnRequestId, string? Note, DateTimeOffset CreatedAt);

    /// <summary>
    /// Represents Product Review Response
    /// </summary>
    public record ProductReviewResponseDto(Guid Id, Guid ProductId, Guid UserId, string ReviewerName, int Rating, string? Title, string? Body,
        string Language, ReviewStatus Status, bool IsVerifiedPurchase, DateTimeOffset CreatedAt);

    /// <summary>
    /// Represents User Response
    /// </summary>
    public record UserResponseDto(Guid Id, string Email, bool EmailConfirmed, string FirstName, string LastName, string? PhoneNumber,
        string PreferredLanguage, UserRole Role, UserStatus Status, bool MarketingConsent, DateTimeOffset CreatedAt, Guid? SupplierId,
        bool GoogleLinked);

    /// <summary>
    /// Represents one User in the admin user list
    /// </summary>
    /// <param name="OrderCount">Number of orders placed with this account</param>
    public record UserListItemResponseDto(Guid Id, string Email, bool EmailConfirmed, string FirstName, string LastName, string? PhoneNumber,
        string PreferredLanguage, UserRole Role, UserStatus Status, bool MarketingConsent, DateTimeOffset CreatedAt, DateTimeOffset? LastLoginAt,
        int OrderCount, Guid? SupplierId, string? SupplierName);

    /// <summary>
    /// Represents a successful Login. Send AccessToken as "Authorization: Bearer {token}"
    /// </summary>
    public record LoginResponseDto(string AccessToken, DateTimeOffset ExpiresAt, Guid UserId, UserRole Role, Guid? SupplierId);

    /// <summary>
    /// Represents Address Response
    /// </summary>
    public record AddressResponseDto(Guid Id, string? Label, string FirstName, string LastName, string? Company, string Street, string? HouseNumber,
        string? AddressLine2, string PostalCode, string City, string? Canton, string CountryCode, string? PhoneNumber, bool IsDefaultShipping,
        bool IsDefaultBilling);

    /// <summary>
    /// Represents Child Profile Response
    /// </summary>
    public record ChildProfileResponseDto(Guid Id, string? Nickname, DateOnly? DueDate, DateOnly? BirthDate);

    /// <summary>
    /// Represents Wishlist Item Response
    /// </summary>
    public record WishlistItemResponseDto(Guid Id, Guid ProductId, DateTimeOffset CreatedAt);

    /// <summary>
    /// Represents Supplier Response
    /// </summary>
    public record SupplierResponseDto(Guid Id, string Name, string? ContactName, string? Email, string? PhoneNumber, string? Website,
        string? VatNumber, string CountryCode, string Currency, int PaymentTermsDays, int? DefaultLeadTimeDays, bool IsActive);

    /// <summary>
    /// Represents Supplier Product Response
    /// </summary>
    public record SupplierProductResponseDto(Guid Id, Guid SupplierId, Guid ProductVariantId, string? SupplierSku, decimal CostPrice, string Currency,
        int MinOrderQuantity, int? LeadTimeDays, bool IsPreferred);

    /// <summary>
    /// Represents Purchase Order Response
    /// </summary>
    public record PurchaseOrderResponseDto(Guid Id, long Number, Guid SupplierId, string SupplierName, PurchaseOrderStatus Status, string Currency,
        decimal TotalCost, DateTimeOffset? OrderedAt, DateOnly? ExpectedDate, DateTimeOffset? ReceivedAt, string? Notes,
        List<PurchaseOrderLineResponseDto> Lines);

    /// <summary>
    /// Represents Purchase Order Line Response
    /// </summary>
    public record PurchaseOrderLineResponseDto(Guid Id, Guid ProductVariantId, int QuantityOrdered, int QuantityReceived, decimal UnitCost);

    /// <summary>
    /// Represents Cart Response
    /// </summary>
    public record CartResponseDto(Guid Id, Guid? UserId, Guid? AnonymousId, List<CartItemResponseDto> Items, decimal Subtotal);

    /// <summary>
    /// Represents Cart Item Response (product name in the requested language)
    /// </summary>
    public record CartItemResponseDto(Guid Id, Guid ProductVariantId, Guid ProductId, string? ProductName, string? Size, string? Color,
        decimal UnitPrice, int Quantity, decimal LineTotal, Guid? GiftListItemId);

    /// <summary>
    /// Represents Gift List Response
    /// </summary>
    public record GiftListResponseDto(Guid Id, Guid OwnerUserId, string Title, string? Message, string ShareCode, DateOnly? EventDate,
        GiftListVisibility Visibility, bool IsActive, List<GiftListItemResponseDto> Items);

    /// <summary>
    /// Represents Gift List Item Response
    /// </summary>
    public record GiftListItemResponseDto(Guid Id, Guid ProductVariantId, int QuantityWanted, int QuantityPurchased, int Priority, string? Note);

    /// <summary>
    /// Represents an Order in a list
    /// </summary>
    public record OrderListItemResponseDto(Guid Id, long OrderNumber, OrderStatus Status, OrderPaymentStatus PaymentStatus,
        FulfillmentStatus FulfillmentStatus, string Currency, decimal GrandTotal, DateTimeOffset? PlacedAt, DateTimeOffset CreatedAt);

    /// <summary>
    /// Represents Order Response with its items
    /// </summary>
    public record OrderResponseDto(Guid Id, long OrderNumber, Guid? UserId, string Email, string Language, OrderStatus Status,
        OrderPaymentStatus PaymentStatus, FulfillmentStatus FulfillmentStatus, string Currency, decimal Subtotal, decimal DiscountTotal,
        decimal ShippingTotal, decimal TaxTotal, decimal GrandTotal, decimal VoucherTotal, decimal AmountDue, string? ShippingMethodName,
        OrderAddressDto ShippingAddress, OrderAddressDto BillingAddress, bool IsGift, string? GiftMessage, string? CustomerNote,
        DateTimeOffset? PlacedAt, DateTimeOffset? CancelledAt, List<OrderItemResponseDto> Items);

    /// <summary>
    /// Represents Order Item Response
    /// </summary>
    public record OrderItemResponseDto(Guid Id, Guid? ProductVariantId, string ProductName, string? VariantName, string Sku, string? ImageUrl,
        decimal UnitPrice, int Quantity, decimal DiscountAmount, decimal VatRate, decimal TaxAmount, decimal LineTotal);

    /// <summary>
    /// Represents one status change of an Order
    /// </summary>
    public record OrderStatusHistoryResponseDto(Guid Id, OrderStatus? FromStatus, OrderStatus ToStatus, string? Note, Guid? ChangedByUserId,
        DateTimeOffset CreatedAt);

    /// <summary>
    /// Represents one Return Request in the admin returns list
    /// </summary>
    /// <param name="CustomerName">First and last name of the order's shipping address</param>
    /// <param name="Email">Email of the order</param>
    /// <param name="ItemCount">Sum of the returned quantities</param>
    public record ReturnListItemResponseDto(Guid Id, long Number, Guid OrderId, long OrderNumber, string? CustomerName, string Email,
        ReturnStatus Status, ReturnResolution Resolution, int ItemCount, decimal? ApprovedAmount, DateTimeOffset CreatedAt);

    /// <summary>
    /// Represents Return Request Response
    /// </summary>
    public record ReturnRequestResponseDto(Guid Id, long Number, Guid OrderId, ReturnStatus Status, ReturnResolution Resolution,
        string? CustomerComment, string? StaffNote, decimal? ApprovedAmount, Guid? StoreCreditVoucherId, DateTimeOffset? ReceivedAt,
        DateTimeOffset CreatedAt, List<ReturnItemResponseDto> Items);

    /// <summary>
    /// Represents Return Item Response
    /// </summary>
    public record ReturnItemResponseDto(Guid Id, Guid OrderItemId, int Quantity, ReturnReason Reason, bool Restock);

    /// <summary>
    /// Represents Voucher Response
    /// </summary>
    public record VoucherResponseDto(Guid Id, string Code, Guid? OwnerUserId, Guid? CampaignId, VoucherSource Source, decimal InitialAmount,
        decimal Balance, string Currency, VoucherStatus Status, DateTimeOffset? ExpiresAt, DateTimeOffset CreatedAt);

    /// <summary>
    /// Represents Voucher Transaction Response
    /// </summary>
    public record VoucherTransactionResponseDto(Guid Id, VoucherTransactionType Type, decimal Amount, decimal BalanceAfter, Guid? OrderId,
        string? Note, DateTimeOffset CreatedAt);

    /// <summary>
    /// Represents Voucher Campaign Response
    /// </summary>
    public record VoucherCampaignResponseDto(Guid Id, string Name, string? Description, string? ClaimCode, decimal VoucherAmount, int? MaxVouchers,
        int IssuedCount, int MaxPerUser, UserDocumentType? RequiredDocumentType, DateTimeOffset StartsAt, DateTimeOffset? EndsAt,
        int? VoucherValidityDays, bool IsActive);

    /// <summary>
    /// Represents Coupon Response
    /// </summary>
    public record CouponResponseDto(Guid Id, string Code, string? Description, DiscountType DiscountType, decimal Value, decimal? MinOrderAmount,
        decimal? MaxDiscountAmount, Guid? CategoryId, int? MaxRedemptions, int? MaxRedemptionsPerCustomer, int RedemptionCount, bool FirstOrderOnly,
        DateTimeOffset? StartsAt, DateTimeOffset? EndsAt, bool IsActive);

    /// <summary>
    /// Represents the result of checking a Coupon
    /// </summary>
    public record CouponValidationResponseDto(bool IsValid, string? Reason, decimal DiscountAmount);


    /// <summary>
    /// Represents Payment Response
    /// </summary>
    public record PaymentResponseDto(Guid Id, Guid OrderId, PaymentProvider Provider, PaymentMethod Method, PaymentStatus Status, decimal Amount,
        decimal RefundedAmount, string Currency, string? ProviderPaymentId, string? ProviderStatus, string? FailureCode, string? FailureMessage,
        string? CardBrand, string? CardLast4, DateTimeOffset? AuthorizedAt, DateTimeOffset? CapturedAt, DateTimeOffset CreatedAt);

    /// <summary>
    /// Represents Refund Response
    /// </summary>
    public record RefundResponseDto(Guid Id, Guid PaymentId, Guid? ReturnRequestId, decimal Amount, string? Reason, RefundStatus Status,
        string? ProviderRefundId, DateTimeOffset? ProcessedAt, DateTimeOffset CreatedAt);

    /// <summary>
    /// Represents an opened online payment
    /// </summary>
    /// <param name="Status">"redirect", or "paid" when there is nothing left to pay</param>
    /// <param name="RedirectUrl">Payment page to send the customer to</param>
    public record PaymentSessionResponseDto(string Status, string? RedirectUrl);

    /// <summary>
    /// Represents how the online payment of an Order stands
    /// </summary>
    /// <param name="Status">"paid", "pending", "failed" or "none"</param>
    public record PaymentSessionStatusResponseDto(string Status);

    /// <summary>
    /// Represents an e-mail of an Order and whether it was sent
    /// </summary>
    public record OrderEmailResponseDto(Guid Id, Guid OrderId, OrderEmailKind Kind, OrderEmailStatus Status, int Attempts, DateTimeOffset? SentAt,
        string? LastError, DateTimeOffset CreatedAt);

    /// <summary>
    /// Represents Shipping Method Response (name in the requested language)
    /// </summary>
    public record ShippingMethodResponseDto(Guid Id, string Code, ShippingCarrier Carrier, string? Name, string? Description, decimal Price,
        decimal? FreeShippingThreshold, int MinDeliveryDays, int MaxDeliveryDays);

    /// <summary>
    /// Represents Shipment Response
    /// </summary>
    public record ShipmentResponseDto(Guid Id, Guid OrderId, ShippingCarrier Carrier, string? TrackingNumber, string? TrackingUrl,
        ShipmentStatus Status, DateTimeOffset? ShippedAt, DateTimeOffset? DeliveredAt, List<ShipmentItemResponseDto> Items);

    /// <summary>
    /// Represents Shipment Item Response
    /// </summary>
    public record ShipmentItemResponseDto(Guid Id, Guid OrderItemId, int Quantity);

    /// <summary>
    /// Represents Orders Tabs Details Response
    /// </summary>
    /// <param name="Total">Total</param>
    /// <param name="NumberOfOrders">Number of Orders</param>
    public record OrderTabsDetailsResponseDto(decimal? Total, int NumberOfOrders);
}