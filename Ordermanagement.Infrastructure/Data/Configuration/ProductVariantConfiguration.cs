using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("ProductVariants", t =>
            t.HasCheckConstraint("CK_ProductVariants_Price", "\"Price\" >= 0"));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Barcode).HasMaxLength(50).IsRequired();
        builder.Property(k => k.Size).HasMaxLength(50).IsRequired(false);
        builder.Property(k => k.Color).HasMaxLength(50).IsRequired(false);
        builder.Property(k => k.Price).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.WeightGrams).IsRequired(false);
        builder.Property(k => k.IsActive).IsRequired();
        builder.Property(k => k.SortOrder).IsRequired();
        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);

        builder.HasOne(q => q.Product)
            .WithMany(q => q.ProductVariants)
            .HasForeignKey(q => q.ProductId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(q => q.AgeRanges)
            .WithMany(q => q.ProductVariants)
            .HasForeignKey(q => q.AgeRangeId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        builder.HasIndex(k => k.Barcode).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
