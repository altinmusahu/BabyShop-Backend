using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Dto;

public class RecordRequestDto
{
    /// <summary>
    /// Represents Creation of Category Translations Request Dto
    /// </summary>
    /// <param name="Language">Language</param>
    /// <param name="Name">Name</param>
    /// <param name="Description">Description</param>
    /// <param name="MetaTitle">Meta Title</param>
    /// <param name="MetaDescription">Meta Description</param>
    public record CreateCategoryTranslationsRequestDto(string Language, string Name, string? Description, string? MetaTitle, string? MetaDescription);

    /// <summary>
    /// Represents Edition of Category Translations Req Dto.
    /// </summary>
    /// <param name="CategoryId">Category Id</param>
    /// <param name="CategoryTranslationId">Category Translation Id</param>
    /// <param name="Name">Name</param>
    /// <param name="MetaTitle">Meta Title</param>
    /// <param name="MetaDescription">Meta Description</param>
    public record EditCategoryTranslationsRequestDto(Guid CategoryId, Guid CategoryTranslationId, string Name, string? MetaTitle, string? MetaDescription);

    /// <summary>
    /// Represents Creation of Brand Request Dto
    /// </summary>
    public record CreateBrandRequestDto(string Name, string Slug);

    /// <summary>
    /// Represents Update of Brand Request Dto. A new logo is sent as a file next to it
    /// </summary>
    /// <param name="RemoveLogo">Removes the current logo without uploading a new one</param>
    public record UpdateBrandRequestDto(string Name, string Slug, bool IsActive, bool RemoveLogo);

    /// <summary>
    /// Represents an uploaded file, independent of ASP.NET's IFormFile
    /// </summary>
    /// <param name="Content">File content</param>
    /// <param name="FileName">Original file name, only the extension is used</param>
    /// <param name="Length">File size in bytes</param>
    public record FileUploadRequestDto(Stream Content, string FileName, long Length);

    /// <summary>
    /// Represents Creation of Age Range Request Dto
    /// </summary>
    public record CreateAgeRangeRequestDto(string Code, string? Label, int MinMonths, int MaxMonths, string? SizeLabel, int SortOrder);

    /// <summary>
    /// Represents edition of Age Range Request Dto
    /// </summary>
    public record EditAgeRangeRequestDto(Guid Id, string Code, string? Label, int MinMonths, int MaxMonths, string? SizeLabel, int SortOrder);

    /// <summary>
    /// Represents Creation of Product Request Dto (with its translations)
    /// </summary>
    public record CreateProductRequestDto(Guid CategoryId, Guid BrandId, string Status, decimal VatRate, bool IsOrganic, bool IsFeatured,
        DateTimeOffset? PublishedAt, List<CreateProductTranslationRequestDto> Translations, Guid? SupplierId = null);

    /// <summary>
    /// Represents one translation of a Product
    /// </summary>
    public record CreateProductTranslationRequestDto(string Language, string Name, string? Description, string? MetaTitle, string? MetaDescription);

    /// <summary>
    /// Represents Update of a Product's settings (not its translations, variants or images)
    /// </summary>
    public record UpdateProductRequestDto(Guid CategoryId, Guid BrandId, string Status, decimal VatRate, bool IsOrganic, bool IsFeatured,
        DateTimeOffset? PublishedAt);

    /// <summary>
    /// Represents the texts of one Product translation; the language comes from the route
    /// </summary>
    public record UpsertProductTranslationRequestDto(string Name, string? Description, string? MetaTitle, string? MetaDescription);

    /// <summary>
    /// Represents Creation of Product Variant Request Dto
    /// </summary>
    public record CreateProductVariantRequestDto(string Barcode, Guid? AgeRangeId, string? Size, string? Color, decimal Price, int? WeightGrams, int SortOrder);

    /// <summary>
    /// Represents Creation of Product Image Request Dto. The image itself is sent as a file next to it
    /// </summary>
    public record CreateProductImageRequestDto(Guid ProductVariantId, bool IsPrimary);

    /// <summary>
    /// Represents a manual stock change (+ in, - out)
    /// </summary>
    public record AdjustStockRequestDto(int QuantityChange, StockMovementType Type, string? Note, Guid? CreatedByUserId);

    /// <summary>
    /// Represents asking for an e-mail when a sold-out Variant is back in stock
    /// </summary>
    public record CreateStockAlertRequestDto(string? Email);

    /// <summary>
    /// Represents Creation of Product Review Request Dto
    /// </summary>
    public record CreateProductReviewRequestDto(Guid UserId, Guid? OrderItemId, int Rating, string? Title, string? Body, string Language);

    /// <summary>
    /// Represents Moderation of a Product Review
    /// </summary>
    public record ModerateProductReviewRequestDto(ReviewStatus Status);

    /// <summary>
    /// Represents Registration of a User
    /// </summary>
    public record RegisterUserRequestDto(string Email, string Password, string FirstName, string LastName, string? PhoneNumber,
        string PreferredLanguage, bool MarketingConsent, Guid? SupplierId);

    /// <summary>
    /// Represents signup as staff request dto
    /// </summary>
    /// <param name="UserId">User Id</param>
    /// <param name="Password">Password</param>
    public record SignupAsStaffRequestDto(Guid UserId, string Password);

    /// <summary>
    /// Represents a Login with email and password
    /// </summary>
    public record LoginRequestDto(string Email, string Password);

    /// <summary>
    /// Represents a Login with Google
    /// </summary>
    /// <param name="Credential">Google ID token from Google Identity Services ("Sign in with Google" button or One Tap)</param>
    /// <param name="PreferredLanguage">Shop language, used when the account is created by this login (fr, de, it, en)</param>
    public record GoogleLoginRequestDto(string Credential, string? PreferredLanguage);

    /// <summary>
    /// Represents changing the Role of a User (admin only)
    /// </summary>
    public record ChangeUserRoleRequestDto(UserRole Role);

    /// <summary>
    /// Represents Creation of Address Request Dto
    /// </summary>
    public record CreateAddressRequestDto(string? Label, string FirstName, string LastName, string? Company, string Street, string? HouseNumber,
        string? AddressLine2, string PostalCode, string City, string? Canton, string CountryCode, string? PhoneNumber, bool IsDefaultShipping,
        bool IsDefaultBilling);

    /// <summary>
    /// Represents Creation of Child Profile Request Dto
    /// </summary>
    public record CreateChildProfileRequestDto(string? Nickname, DateOnly? DueDate, DateOnly? BirthDate);

    /// <summary>
    /// Represents adding a Product to the Wishlist
    /// </summary>
    public record AddWishlistItemRequestDto(Guid ProductId);

    /// <summary>
    /// Represents Creation of Supplier Request Dto
    /// </summary>
    public record CreateSupplierRequestDto(string Name, string? ContactName, string? Email, string? PhoneNumber, string? Website, string? VatNumber,
        string? Street, string? PostalCode, string? City, string CountryCode, string Currency, int PaymentTermsDays, int? DefaultLeadTimeDays,
        string? Notes);

    /// <summary>
    /// Represents a Variant a Supplier sells
    /// </summary>
    public record CreateSupplierProductRequestDto(Guid ProductVariantId, string? SupplierSku, decimal CostPrice, string Currency, int MinOrderQuantity,
        int? LeadTimeDays, bool IsPreferred);

    /// <summary>
    /// Represents Creation of Purchase Order Request Dto (with its lines)
    /// </summary>
    public record CreatePurchaseOrderRequestDto(Guid SupplierId, string Currency, DateOnly? ExpectedDate, string? Notes, Guid? CreatedByUserId,
        List<CreatePurchaseOrderLineRequestDto> Lines);

    /// <summary>
    /// Represents one line of a Purchase Order
    /// </summary>
    public record CreatePurchaseOrderLineRequestDto(Guid ProductVariantId, int QuantityOrdered, decimal UnitCost);

    /// <summary>
    /// Represents Creation of Cart Request Dto (UserId for members, AnonymousId for guests)
    /// </summary>
    public record CreateCartRequestDto(Guid? UserId, Guid? AnonymousId);

    /// <summary>
    /// Represents adding an item to the Cart
    /// </summary>
    public record AddCartItemRequestDto(Guid ProductVariantId, int Quantity, Guid? GiftListItemId);

    /// <summary>
    /// Represents Creation of Gift List Request Dto
    /// </summary>
    public record CreateGiftListRequestDto(Guid OwnerUserId, string Title, string? Message, DateOnly? EventDate, GiftListVisibility Visibility,
        Guid? ShippingAddressId);

    /// <summary>
    /// Represents adding an item to a Gift List
    /// </summary>
    public record AddGiftListItemRequestDto(Guid ProductVariantId, int QuantityWanted, int Priority, string? Note);

    /// <summary>
    /// Represents an address copied into an Order (used in requests and responses)
    /// </summary>
    public record OrderAddressDto(string FirstName, string LastName, string? Company, string Street, string? HouseNumber, string? AddressLine2,
        string PostalCode, string City, string? Canton, string CountryCode, string? PhoneNumber);

    /// <summary>
    /// Represents placing an Order from a Cart. BillingAddress defaults to ShippingAddress
    /// </summary>
    public record PlaceOrderRequestDto(Guid CartId, string Email, string Language, Guid ShippingMethodId, OrderAddressDto ShippingAddress,
        OrderAddressDto? BillingAddress, bool IsGift, string? GiftMessage, string? CustomerNote);

    /// <summary>
    /// Represents changing the status of an Order
    /// </summary>
    public record ChangeOrderStatusRequestDto(OrderStatus Status, string? Note, Guid? ChangedByUserId);

    /// <summary>
    /// Represents Creation of Return Request Dto (with its items)
    /// </summary>
    public record CreateReturnRequestDto(Guid OrderId, ReturnResolution Resolution, string? CustomerComment, List<CreateReturnItemRequestDto> Items);

    /// <summary>
    /// Represents one returned Order Item
    /// </summary>
    public record CreateReturnItemRequestDto(Guid OrderItemId, int Quantity, ReturnReason Reason, bool Restock);

    /// <summary>
    /// Represents changing the status of a Return Request
    /// </summary>
    public record UpdateReturnStatusRequestDto(ReturnStatus Status, decimal? ApprovedAmount, string? StaffNote);

    /// <summary>
    /// Represents issuing a Voucher manually
    /// </summary>
    public record IssueVoucherRequestDto(Guid? OwnerUserId, decimal Amount, string Currency, DateTimeOffset? ExpiresAt, string? Note, Guid? CreatedByUserId);

    /// <summary>
    /// Represents paying part of an Order with a Voucher
    /// </summary>
    public record RedeemVoucherRequestDto(decimal Amount, Guid OrderId);

    /// <summary>
    /// Represents Creation of Voucher Campaign Request Dto
    /// </summary>
    public record CreateVoucherCampaignRequestDto(string Name, string? Description, string? ClaimCode, decimal VoucherAmount, int? MaxVouchers,
        int MaxPerUser, UserDocumentType? RequiredDocumentType, DateTimeOffset StartsAt, DateTimeOffset? EndsAt, int? VoucherValidityDays);

    /// <summary>
    /// Represents claiming a Voucher from a Campaign
    /// </summary>
    public record ClaimVoucherCampaignRequestDto(string ClaimCode, Guid UserId);

    /// <summary>
    /// Represents Creation of Coupon Request Dto
    /// </summary>
    public record CreateCouponRequestDto(string Code, string? Description, DiscountType DiscountType, decimal Value, decimal? MinOrderAmount,
        decimal? MaxDiscountAmount, Guid? CategoryId, int? MaxRedemptions, int? MaxRedemptionsPerCustomer, bool FirstOrderOnly,
        DateTimeOffset? StartsAt, DateTimeOffset? EndsAt);

    /// <summary>
    /// Represents Edition of Coupon Request Dto
    /// </summary>
    public record EditCouponRequestDto(Guid Id, string Code, string? Description, DiscountType DiscountType, decimal Value, decimal? MinOrderAmount,
        decimal? MaxDiscountAmount, Guid? CategoryId, int? MaxRedemptions, int? MaxRedemptionsPerCustomer, bool FirstOrderOnly,
        DateTimeOffset? StartsAt, DateTimeOffset? EndsAt);

    /// <summary>
    /// Represents checking a Coupon against an order amount
    /// </summary>
    public record ValidateCouponRequestDto(string Code, decimal OrderAmount, Guid? UserId, string? Email);

    /// <summary>
    /// Represents Creation of Payment Request Dto
    /// </summary>
    public record CreatePaymentRequestDto(Guid OrderId, PaymentProvider Provider, PaymentMethod Method, decimal Amount, string Currency,
        string? ProviderPaymentId);

    /// <summary>
    /// Represents a status update of a Payment (usually coming from the provider)
    /// </summary>
    public record UpdatePaymentStatusRequestDto(PaymentStatus Status, string? ProviderStatus, string? FailureCode, string? FailureMessage,
        string? CardBrand, string? CardLast4);

    /// <summary>
    /// Represents Creation of Refund Request Dto
    /// </summary>
    public record CreateRefundRequestDto(decimal Amount, string? Reason, Guid? ReturnRequestId, Guid? CreatedByUserId);

    /// <summary>
    /// Represents a webhook received from a payment provider
    /// </summary>
    public record RecordPaymentWebhookRequestDto(string EventId, string EventType, string Payload);

    /// <summary>
    /// Represents opening an online payment page for an Order
    /// </summary>
    /// <param name="Method">Twint, ApplePay, Card, PostFinance or Any</param>
    /// <param name="VoucherCode">Not used: a voucher is redeemed with /api/vouchers/{code}/redeem before paying</param>
    /// <param name="ReturnUrl">The shop's confirmation page of this Order</param>
    public record StartPaymentSessionRequestDto(string? Method, string? VoucherCode, string? ReturnUrl);

    /// <summary>
    /// Represents Creation of Shipping Method Request Dto (with its translations)
    /// </summary>
    public record CreateShippingMethodRequestDto(string Code, ShippingCarrier Carrier, decimal Price, decimal? FreeShippingThreshold, int MinDeliveryDays,
        int MaxDeliveryDays, int SortOrder, List<CreateShippingMethodTranslationRequestDto> Translations);

    /// <summary>
    /// Represents one translation of a Shipping Method
    /// </summary>
    public record CreateShippingMethodTranslationRequestDto(string Language, string Name, string? Description);

    /// <summary>
    /// Represents Creation of Shipment Request Dto (with its items)
    /// </summary>
    public record CreateShipmentRequestDto(Guid OrderId, ShippingCarrier Carrier, string? TrackingNumber, string? TrackingUrl,
        List<CreateShipmentItemRequestDto> Items);

    /// <summary>
    /// Represents one Order Item in a Shipment
    /// </summary>
    public record CreateShipmentItemRequestDto(Guid OrderItemId, int Quantity);

    /// <summary>
    /// Represents changing the status of a Shipment
    /// </summary>
    public record UpdateShipmentStatusRequestDto(ShipmentStatus Status);

    /// <summary>
    /// Represents updating category translations
    /// </summary>
    /// <param name="CategoryTranslationId"></param>
    /// <param name="Name"></param>
    /// <param name="Description"></param>
    /// <param name="MetaTitle"></param>
    /// <param name="MetaDescription"></param>
    public record UpdateCategoryTranslationRequestDto(Guid CategoryTranslationId, string Name, string Description, string MetaTitle, string MetaDescription);
}