using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("CartItems", t =>
            t.HasCheckConstraint("CK_CartItems_Quantity", "\"Quantity\" > 0"));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Quantity).IsRequired();
        builder.Property(k => k.AddedAt).HasDefaultValueSql("now()").IsRequired();

        builder.HasOne(q => q.Cart)
            .WithMany(q => q.Items)
            .HasForeignKey(q => q.CartId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(q => q.ProductVariant)
            .WithMany()
            .HasForeignKey(q => q.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.GiftListItem)
            .WithMany()
            .HasForeignKey(q => q.GiftListItemId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasKey(k => k.Id);
    }
}
