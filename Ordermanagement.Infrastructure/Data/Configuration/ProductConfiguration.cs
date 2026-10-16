using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Status).IsRequired();
        builder.Property(k => k.VatRate).HasPrecision(3, 2).IsRequired();
        builder.Property(k => k.IsOrganic).IsRequired();
        builder.Property(k => k.IsFeatured).IsRequired();
        builder.Property(k => k.PublishedAt).HasColumnType("datetimeoffset").IsRequired(false);
        builder.Property(k => k.CreatedAt).HasColumnType("datetimeoffset").IsRequired();
        builder.Property(k => k.UpdatedAt).HasColumnType("datetimeoffset").IsRequired(false);

        builder.HasOne(q => q.Category)
            .WithMany(q => q.Products)
            .HasForeignKey(q => q.CategoryId)
            .IsRequired();

        builder.HasOne(q => q.Brand)
            .WithMany(q => q.Products)
            .HasForeignKey(q => q.BrandId)
            .IsRequired();

        builder.HasKey(k => k.Id);
    }
}