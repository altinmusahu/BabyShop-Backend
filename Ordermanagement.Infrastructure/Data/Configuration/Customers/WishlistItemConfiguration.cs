using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class WishlistItemConfiguration : IEntityTypeConfiguration<WishlistItem>
{
    public void Configure(EntityTypeBuilder<WishlistItem> builder)
    {
        builder.ToTable("WishlistItems");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();

        builder.HasOne(q => q.User)
            .WithMany(q => q.WishlistItems)
            .HasForeignKey(q => q.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(q => q.Product)
            .WithMany()
            .HasForeignKey(q => q.ProductId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasIndex(k => new { k.UserId, k.ProductId }).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
