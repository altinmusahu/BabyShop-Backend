using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordermanagement.Domain.Entities;

namespace BabyShop.Infrastructure.Data.Configuration;

public class CategoryTranslationsConfiguration : IEntityTypeConfiguration<CategoryTranslations>
{
    public void Configure(EntityTypeBuilder<CategoryTranslations> builder)
    {
        builder.ToTable("CategoryTranslations");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Language).HasMaxLength(10).IsRequired();
        builder.Property(k => k.Name).HasMaxLength(200).IsRequired();
        builder.Property(k => k.Description).IsRequired(false);
        builder.Property(k => k.MetaTitle).HasMaxLength(200).IsRequired(false);
        builder.Property(k => k.MetaDescription).HasMaxLength(500).IsRequired(false);

        builder.HasOne(q => q.Category)
            .WithMany(q => q.CategoryTranslations)
            .HasForeignKey(q => q.CategoryId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasIndex(k => new { k.CategoryId, k.Language }).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
