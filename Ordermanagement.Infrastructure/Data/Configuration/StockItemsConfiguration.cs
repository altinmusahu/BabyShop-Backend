using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class StockItemsConfiguration : IEntityTypeConfiguration<StockItems>
{
    public void Configure(EntityTypeBuilder<StockItems> builder)
    {
        builder.ToTable("StockItems", t =>
        {
            t.HasCheckConstraint("CK_StockItems_QuantityOnHand", "\"QuantityOnHand\" >= 0");
            t.HasCheckConstraint("CK_StockItems_QuantityReserved", "\"QuantityReserved\" >= 0");
            t.HasCheckConstraint("CK_StockItems_ReorderLevel", "\"ReorderLevel\" >= 0");
        });

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.QuantityOnHand).IsRequired();
        builder.Property(k => k.QuantityReserved).IsRequired();
        builder.Property(k => k.ReorderLevel).IsRequired();

        builder.HasOne(q => q.ProductVariant)
            .WithMany(q => q.StockItems)
            .HasForeignKey(q => q.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasKey(k => k.Id);
    }
}
