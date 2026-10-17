using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class CouponRedemptionConfiguration : IEntityTypeConfiguration<CouponRedemption>
{
    public void Configure(EntityTypeBuilder<CouponRedemption> builder)
    {
        builder.ToTable("CouponRedemptions");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Email).HasMaxLength(320).IsRequired();
        builder.Property(k => k.DiscountAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();

        builder.HasOne(q => q.Coupon)
            .WithMany(q => q.Redemptions)
            .HasForeignKey(q => q.CouponId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.Order)
            .WithMany()
            .HasForeignKey(q => q.OrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.User)
            .WithMany()
            .HasForeignKey(q => q.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasIndex(k => new { k.CouponId, k.OrderId }).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
