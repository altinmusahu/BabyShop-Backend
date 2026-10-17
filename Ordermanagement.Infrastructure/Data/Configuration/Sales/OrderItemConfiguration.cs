using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems", t =>
            t.HasCheckConstraint("CK_OrderItems_Quantity", "\"Quantity\" > 0 AND \"UnitPrice\" >= 0 AND \"DiscountAmount\" >= 0"));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.ProductName).HasMaxLength(300).IsRequired();
        builder.Property(k => k.VariantName).HasMaxLength(150).IsRequired(false);
        builder.Property(k => k.Sku).HasMaxLength(64).IsRequired();
        builder.Property(k => k.ImageUrl).HasMaxLength(1024).IsRequired(false);
        builder.Property(k => k.UnitPrice).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.Quantity).IsRequired();
        builder.Property(k => k.DiscountAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.VatRate).HasPrecision(5, 2).IsRequired();
        builder.Property(k => k.TaxAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.LineTotal).HasPrecision(18, 2).IsRequired();

        builder.HasOne(q => q.Order)
            .WithMany(q => q.Items)
            .HasForeignKey(q => q.OrderId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(q => q.ProductVariant)
            .WithMany()
            .HasForeignKey(q => q.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasOne(q => q.GiftListItem)
            .WithMany()
            .HasForeignKey(q => q.GiftListItemId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasKey(k => k.Id);
    }
}
