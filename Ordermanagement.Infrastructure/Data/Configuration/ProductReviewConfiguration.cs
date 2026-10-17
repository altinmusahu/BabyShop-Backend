using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class ProductReviewConfiguration : IEntityTypeConfiguration<ProductReview>
{
    public void Configure(EntityTypeBuilder<ProductReview> builder)
    {
        builder.ToTable("ProductReviews", t =>
            t.HasCheckConstraint("CK_ProductReviews_Rating", "\"Rating\" BETWEEN 1 AND 5"));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Rating).IsRequired();
        builder.Property(k => k.Title).HasMaxLength(150).IsRequired(false);
        builder.Property(k => k.Body).HasMaxLength(4000).IsRequired(false);
        builder.Property(k => k.Language).HasMaxLength(2).IsRequired();
        builder.Property(k => k.Status).HasConversion<string>().HasMaxLength(32).IsRequired();

        builder.HasOne(q => q.Product)
            .WithMany()
            .HasForeignKey(q => q.ProductId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.User)
            .WithMany()
            .HasForeignKey(q => q.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.OrderItem)
            .WithMany()
            .HasForeignKey(q => q.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasIndex(k => new { k.ProductId, k.UserId }).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
