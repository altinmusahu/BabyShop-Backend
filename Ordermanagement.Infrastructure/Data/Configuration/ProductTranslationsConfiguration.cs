using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class ProductTranslationsConfiguration : IEntityTypeConfiguration<ProductTranslations>
{
    public void Configure(EntityTypeBuilder<ProductTranslations> builder)
    {
        builder.ToTable("ProductTranslations");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Language).HasMaxLength(10).IsRequired();
        builder.Property(k => k.Name).HasMaxLength(200).IsRequired();
        builder.Property(k => k.Description).IsRequired(false);
        builder.Property(k => k.MetaTitle).HasMaxLength(200).IsRequired(false);
        builder.Property(k => k.MetaDescription).HasMaxLength(500).IsRequired(false);

        builder.HasOne(q => q.Product)
            .WithMany(q => q.ProductTranslations)
            .HasForeignKey(q => q.ProductId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasIndex(k => new { k.ProductId, k.Language }).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
