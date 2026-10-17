using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("Shipments");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Carrier).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.TrackingNumber).HasMaxLength(64).IsRequired(false);
        builder.Property(k => k.TrackingUrl).HasMaxLength(1024).IsRequired(false);
        builder.Property(k => k.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.ShippedAt).IsRequired(false);
        builder.Property(k => k.DeliveredAt).IsRequired(false);

        builder.HasOne(q => q.Order)
            .WithMany(q => q.Shipments)
            .HasForeignKey(q => q.OrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasKey(k => k.Id);
    }
}
