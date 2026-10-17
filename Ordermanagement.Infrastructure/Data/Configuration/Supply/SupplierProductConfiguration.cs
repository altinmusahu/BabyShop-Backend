using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class SupplierProductConfiguration : IEntityTypeConfiguration<SupplierProduct>
{
    public void Configure(EntityTypeBuilder<SupplierProduct> builder)
    {
        builder.ToTable("SupplierProducts", t =>
            t.HasCheckConstraint("CK_SupplierProducts_CostPrice", "\"CostPrice\" >= 0"));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.SupplierSku).HasMaxLength(64).IsRequired(false);
        builder.Property(k => k.CostPrice).HasPrecision(18, 4).IsRequired();
        builder.Property(k => k.Currency).HasMaxLength(3).IsRequired();
        builder.Property(k => k.MinOrderQuantity).IsRequired();
        builder.Property(k => k.LeadTimeDays).IsRequired(false);
        builder.Property(k => k.IsPreferred).IsRequired();

        builder.HasOne(q => q.Supplier)
            .WithMany(q => q.SupplierProducts)
            .HasForeignKey(q => q.SupplierId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.ProductVariant)
            .WithMany()
            .HasForeignKey(q => q.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasIndex(k => new { k.SupplierId, k.ProductVariantId }).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
