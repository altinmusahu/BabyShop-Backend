using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class PurchaseOrderLineConfiguration : IEntityTypeConfiguration<PurchaseOrderLine>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderLine> builder)
    {
        builder.ToTable("PurchaseOrderLines", t =>
            t.HasCheckConstraint("CK_PurchaseOrderLines_Quantity", "\"QuantityOrdered\" > 0 AND \"QuantityReceived\" >= 0"));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.QuantityOrdered).IsRequired();
        builder.Property(k => k.QuantityReceived).IsRequired();
        builder.Property(k => k.UnitCost).HasPrecision(18, 4).IsRequired();

        builder.HasOne(q => q.PurchaseOrder)
            .WithMany(q => q.Lines)
            .HasForeignKey(q => q.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(q => q.ProductVariant)
            .WithMany()
            .HasForeignKey(q => q.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasKey(k => k.Id);
    }
}
