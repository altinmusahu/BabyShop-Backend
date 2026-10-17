using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class GiftListConfiguration : IEntityTypeConfiguration<GiftList>
{
    public void Configure(EntityTypeBuilder<GiftList> builder)
    {
        builder.ToTable("GiftLists");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Title).HasMaxLength(150).IsRequired();
        builder.Property(k => k.Message).HasMaxLength(1000).IsRequired(false);
        builder.Property(k => k.ShareCode).HasMaxLength(16).IsRequired();
        builder.Property(k => k.EventDate).IsRequired(false);
        builder.Property(k => k.Visibility).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.IsActive).IsRequired();

        builder.HasOne(q => q.OwnerUser)
            .WithMany()
            .HasForeignKey(q => q.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.ShippingAddress)
            .WithMany()
            .HasForeignKey(q => q.ShippingAddressId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasIndex(k => k.ShareCode).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
