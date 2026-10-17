using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("Coupons", t =>
        {
            t.HasCheckConstraint("CK_Coupons_Value", "\"Value\" >= 0");
            t.HasCheckConstraint("CK_Coupons_Percentage", "\"DiscountType\" <> 'Percentage' OR \"Value\" <= 100");
        });

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Code).HasMaxLength(32).IsRequired();
        builder.Property(k => k.Description).HasMaxLength(500).IsRequired(false);
        builder.Property(k => k.DiscountType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Value).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.MinOrderAmount).HasPrecision(18, 2).IsRequired(false);
        builder.Property(k => k.MaxDiscountAmount).HasPrecision(18, 2).IsRequired(false);
        builder.Property(k => k.MaxRedemptions).IsRequired(false);
        builder.Property(k => k.MaxRedemptionsPerCustomer).IsRequired(false);
        builder.Property(k => k.RedemptionCount).IsRequired();
        builder.Property(k => k.FirstOrderOnly).IsRequired();
        builder.Property(k => k.StartsAt).IsRequired(false);
        builder.Property(k => k.EndsAt).IsRequired(false);
        builder.Property(k => k.IsActive).IsRequired();
        builder.Property(k => k.RowVersion).IsRowVersion();

        builder.HasOne(q => q.Category)
            .WithMany()
            .HasForeignKey(q => q.CategoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasIndex(k => k.Code).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
