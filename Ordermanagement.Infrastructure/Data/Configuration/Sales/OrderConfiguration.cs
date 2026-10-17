using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders", t =>
        {
            t.HasCheckConstraint("CK_Orders_Totals", "\"GrandTotal\" >= 0 AND \"VoucherTotal\" >= 0 AND \"VoucherTotal\" <= \"GrandTotal\"");
            t.HasCheckConstraint("CK_Orders_AmountDue", "\"AmountDue\" = \"GrandTotal\" - \"VoucherTotal\"");
        });

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.OrderNumber).HasDefaultValueSql($"nextval('\"{BabyShopDbContext.OrderNumbers}\"')").IsRequired();
        builder.Property(k => k.Email).HasMaxLength(320).IsRequired();
        builder.Property(k => k.Language).HasMaxLength(2).IsRequired();
        builder.Property(k => k.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.PaymentStatus).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.FulfillmentStatus).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Currency).HasMaxLength(3).IsRequired();
        builder.Property(k => k.Subtotal).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.DiscountTotal).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.ShippingTotal).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.TaxTotal).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.GrandTotal).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.VoucherTotal).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.AmountDue).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.ShippingMethodName).HasMaxLength(150).IsRequired(false);
        builder.Property(k => k.IsGift).IsRequired();
        builder.Property(k => k.GiftMessage).HasMaxLength(500).IsRequired(false);
        builder.Property(k => k.CustomerNote).HasMaxLength(1000).IsRequired(false);
        builder.Property(k => k.PlacedAt).IsRequired(false);
        builder.Property(k => k.CancelledAt).IsRequired(false);
        builder.Property(k => k.CancelReason).HasMaxLength(500).IsRequired(false);

        // Stored as ShippingAddress_* and BillingAddress_* columns in the Orders table
        builder.OwnsOne(q => q.ShippingAddress, ConfigureAddress);
        builder.OwnsOne(q => q.BillingAddress, ConfigureAddress);
        builder.Navigation(q => q.ShippingAddress).IsRequired();
        builder.Navigation(q => q.BillingAddress).IsRequired();

        builder.HasOne(q => q.User)
            .WithMany()
            .HasForeignKey(q => q.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasOne(q => q.ShippingMethod)
            .WithMany()
            .HasForeignKey(q => q.ShippingMethodId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasOne(q => q.GiftList)
            .WithMany()
            .HasForeignKey(q => q.GiftListId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasIndex(k => k.OrderNumber).IsUnique();

        builder.HasKey(k => k.Id);
    }

    private static void ConfigureAddress(OwnedNavigationBuilder<Order, OrderAddress> address)
    {
        address.Property(k => k.FirstName).HasMaxLength(100).IsRequired();
        address.Property(k => k.LastName).HasMaxLength(100).IsRequired();
        address.Property(k => k.Company).HasMaxLength(150).IsRequired(false);
        address.Property(k => k.Street).HasMaxLength(200).IsRequired();
        address.Property(k => k.HouseNumber).HasMaxLength(20).IsRequired(false);
        address.Property(k => k.AddressLine2).HasMaxLength(200).IsRequired(false);
        address.Property(k => k.PostalCode).HasMaxLength(16).IsRequired();
        address.Property(k => k.City).HasMaxLength(100).IsRequired();
        address.Property(k => k.Canton).HasMaxLength(2).IsRequired(false);
        address.Property(k => k.CountryCode).HasMaxLength(2).IsRequired();
        address.Property(k => k.PhoneNumber).HasMaxLength(32).IsRequired(false);
    }
}
