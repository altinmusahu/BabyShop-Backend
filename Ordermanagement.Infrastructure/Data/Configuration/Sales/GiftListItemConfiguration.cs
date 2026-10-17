using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class GiftListItemConfiguration : IEntityTypeConfiguration<GiftListItem>
{
    public void Configure(EntityTypeBuilder<GiftListItem> builder)
    {
        builder.ToTable("GiftListItems", t =>
            t.HasCheckConstraint("CK_GiftListItems_Quantity", "\"QuantityWanted\" > 0 AND \"QuantityPurchased\" >= 0"));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.QuantityWanted).IsRequired();
        builder.Property(k => k.QuantityPurchased).IsRequired();
        builder.Property(k => k.Priority).IsRequired();
        builder.Property(k => k.Note).HasMaxLength(500).IsRequired(false);

        builder.HasOne(q => q.GiftList)
            .WithMany(q => q.Items)
            .HasForeignKey(q => q.GiftListId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(q => q.ProductVariant)
            .WithMany()
            .HasForeignKey(q => q.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasKey(k => k.Id);
    }
}
