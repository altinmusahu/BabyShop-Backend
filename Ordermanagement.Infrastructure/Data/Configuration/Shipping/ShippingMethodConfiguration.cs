using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class ShippingMethodConfiguration : IEntityTypeConfiguration<ShippingMethod>
{
    public void Configure(EntityTypeBuilder<ShippingMethod> builder)
    {
        builder.ToTable("ShippingMethods", t =>
            t.HasCheckConstraint("CK_ShippingMethods_Days", "\"MinDeliveryDays\" >= 0 AND \"MaxDeliveryDays\" >= \"MinDeliveryDays\""));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Code).HasMaxLength(64).IsRequired();
        builder.Property(k => k.Carrier).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Price).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.FreeShippingThreshold).HasPrecision(18, 2).IsRequired(false);
        builder.Property(k => k.MinDeliveryDays).IsRequired();
        builder.Property(k => k.MaxDeliveryDays).IsRequired();
        builder.Property(k => k.IsActive).IsRequired();
        builder.Property(k => k.SortOrder).IsRequired();

        builder.HasIndex(k => k.Code).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
