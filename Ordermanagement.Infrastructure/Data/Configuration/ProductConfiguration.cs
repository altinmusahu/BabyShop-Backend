using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Status).HasMaxLength(50).IsRequired();
        builder.Property(k => k.VatRate).HasPrecision(4, 2).IsRequired();
        builder.Property(k => k.IsOrganic).IsRequired();
        builder.Property(k => k.IsFeatured).IsRequired();
        builder.Property(k => k.PublishedAt).IsRequired(false);
        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);

        builder.HasOne(q => q.Category)
            .WithMany(q => q.Products)
            .HasForeignKey(q => q.CategoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.Brand)
            .WithMany(q => q.Products)
            .HasForeignKey(q => q.BrandId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.Supplier)
            .WithMany(q => q.Products)
            .HasForeignKey(q => q.SupplierId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired(false);

        builder.HasKey(k => k.Id);
    }
}
