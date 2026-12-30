using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class StockAlertConfiguration : IEntityTypeConfiguration<StockAlert>
{
    public void Configure(EntityTypeBuilder<StockAlert> builder)
    {
        builder.ToTable("StockAlerts");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.Email).HasMaxLength(320).IsRequired();
        builder.Property(k => k.Language).HasMaxLength(5).IsRequired();
        builder.Property(k => k.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Restarts).IsRequired();
        builder.Property(k => k.Attempts).IsRequired();
        builder.Property(k => k.NextAttemptAt).IsRequired();
        builder.Property(k => k.SentAt).IsRequired(false);
        builder.Property(k => k.LastError).HasMaxLength(500).IsRequired(false);

        builder.HasOne(q => q.ProductVariant)
            .WithMany()
            .HasForeignKey(q => q.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        // One open alert per address and variant. Once it was sent, the customer may ask again
        builder.HasIndex(k => new { k.ProductVariantId, k.Email }).IsUnique().HasFilter("\"Status\" <> 'Sent'");
        builder.HasIndex(k => new { k.Status, k.NextAttemptAt });

        builder.HasKey(k => k.Id);
    }
}
