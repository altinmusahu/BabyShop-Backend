using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class ProductImagesConfiguration : IEntityTypeConfiguration<ProductImages>
{
    public void Configure(EntityTypeBuilder<ProductImages> builder)
    {
        builder.ToTable("ProductImages");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.FileUrl).HasMaxLength(2048).IsRequired();
        builder.Property(k => k.IsPrimary).IsRequired();

        builder.HasOne(q => q.Product)
            .WithMany(q => q.ProductImages)
            .HasForeignKey(q => q.ProductId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        // NoAction: SQL Server rejects two cascade paths from Product (directly and via ProductVariant)
        builder.HasOne(q => q.ProductVariant)
            .WithMany()
            .HasForeignKey(q => q.ProductVariantId)
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired();

        builder.HasKey(k => k.Id);
    }
}
