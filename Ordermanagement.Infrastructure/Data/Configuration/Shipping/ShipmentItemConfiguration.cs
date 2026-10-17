using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class ShipmentItemConfiguration : IEntityTypeConfiguration<ShipmentItem>
{
    public void Configure(EntityTypeBuilder<ShipmentItem> builder)
    {
        builder.ToTable("ShipmentItems", t =>
            t.HasCheckConstraint("CK_ShipmentItems_Quantity", "\"Quantity\" > 0"));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Quantity).IsRequired();

        builder.HasOne(q => q.Shipment)
            .WithMany(q => q.Items)
            .HasForeignKey(q => q.ShipmentId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(q => q.OrderItem)
            .WithMany()
            .HasForeignKey(q => q.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasKey(k => k.Id);
    }
}
