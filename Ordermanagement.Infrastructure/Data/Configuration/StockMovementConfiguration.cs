using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Type).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.QuantityChange).IsRequired();
        builder.Property(k => k.Note).HasMaxLength(500).IsRequired(false);
        builder.Property(k => k.CreatedByUserId).IsRequired(false);
        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();

        builder.HasOne(q => q.ProductVariant)
            .WithMany()
            .HasForeignKey(q => q.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.Order)
            .WithMany()
            .HasForeignKey(q => q.OrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasOne(q => q.PurchaseOrder)
            .WithMany()
            .HasForeignKey(q => q.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasOne(q => q.ReturnRequest)
            .WithMany()
            .HasForeignKey(q => q.ReturnRequestId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasKey(k => k.Id);
    }
}
