using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class ShippingMethodTranslationConfiguration : IEntityTypeConfiguration<ShippingMethodTranslation>
{
    public void Configure(EntityTypeBuilder<ShippingMethodTranslation> builder)
    {
        builder.ToTable("ShippingMethodTranslations");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Language).HasMaxLength(2).IsRequired();
        builder.Property(k => k.Name).HasMaxLength(150).IsRequired();
        builder.Property(k => k.Description).HasMaxLength(500).IsRequired(false);

        builder.HasOne(q => q.ShippingMethod)
            .WithMany(q => q.Translations)
            .HasForeignKey(q => q.ShippingMethodId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasIndex(k => new { k.ShippingMethodId, k.Language }).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
