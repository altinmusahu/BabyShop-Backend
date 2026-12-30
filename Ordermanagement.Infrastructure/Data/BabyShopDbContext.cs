using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Ordermanagement.Domain.Entities;

namespace BabyShop.Infrastructure.Data;

public class BabyShopDbContext : DbContext
{
    // Sequences that give orders, returns and purchase orders a readable number
    public const string OrderNumbers = "OrderNumbers";
    public const string ReturnNumbers = "ReturnNumbers";
    public const string PurchaseOrderNumbers = "PurchaseOrderNumbers";

    public BabyShopDbContext(DbContextOptions<BabyShopDbContext> options) : base(options) { }

    // Catalog
    public DbSet<AgeRanges> AgeRanges => Set<AgeRanges>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<CategoryTranslations> CategoryTranslations => Set<CategoryTranslations>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImages> ProductImages => Set<ProductImages>();
    public DbSet<ProductTranslations> ProductTranslations => Set<ProductTranslations>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<StockItems> StockItems => Set<StockItems>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<StockAlert> StockAlerts => Set<StockAlert>();
    public DbSet<ProductReview> ProductReviews => Set<ProductReview>();

    // Customers
    public DbSet<User> Users => Set<User>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<UserDocument> UserDocuments => Set<UserDocument>();
    public DbSet<ChildProfile> ChildProfiles => Set<ChildProfile>();
    public DbSet<ExternalLogin> ExternalLogins => Set<ExternalLogin>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();

    // Supply
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<SupplierProduct> SupplierProducts => Set<SupplierProduct>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderLine> PurchaseOrderLines => Set<PurchaseOrderLine>();

    // Sales
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<GiftList> GiftLists => Set<GiftList>();
    public DbSet<GiftListItem> GiftListItems => Set<GiftListItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderStatusHistory> OrderStatusHistory => Set<OrderStatusHistory>();
    public DbSet<OrderEmail> OrderEmails => Set<OrderEmail>();
    public DbSet<ReturnRequest> ReturnRequests => Set<ReturnRequest>();
    public DbSet<ReturnItem> ReturnItems => Set<ReturnItem>();

    // Promotions
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<VoucherTransaction> VoucherTransactions => Set<VoucherTransaction>();
    public DbSet<VoucherCampaign> VoucherCampaigns => Set<VoucherCampaign>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<CouponRedemption> CouponRedemptions => Set<CouponRedemption>();

    // Payments
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Refund> Refunds => Set<Refund>();
    public DbSet<PaymentWebhookEvent> PaymentWebhookEvents => Set<PaymentWebhookEvent>();

    // Shipping
    public DbSet<ShippingMethod> ShippingMethods => Set<ShippingMethod>();
    public DbSet<ShippingMethodTranslation> ShippingMethodTranslations => Set<ShippingMethodTranslation>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<ShipmentItem> ShipmentItems => Set<ShipmentItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasSequence<long>(OrderNumbers).StartsAt(100000);
        modelBuilder.HasSequence<long>(ReturnNumbers).StartsAt(1000);
        modelBuilder.HasSequence<long>(PurchaseOrderNumbers).StartsAt(1000);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BabyShopDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        // Every entity with an UpdatedAt column gets it set when it changes
        foreach (var entry in ChangeTracker.Entries().Where(e => e.State == EntityState.Modified))
        {
            if (entry.Metadata.FindProperty("UpdatedAt") is not null)
                entry.Property("UpdatedAt").CurrentValue = DateTimeOffset.UtcNow;
        }

        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}
