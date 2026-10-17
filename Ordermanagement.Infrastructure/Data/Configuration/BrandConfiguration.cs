using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordermanagement.Domain.Entities;

namespace BabyShop.Infrastructure.Data.Configuration;

public class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.ToTable("Brands");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Name).HasMaxLength(200).IsRequired();
        builder.Property(k => k.Slug).HasMaxLength(200).IsRequired();
        builder.Property(k => k.LogoUrl).HasMaxLength(2048).IsRequired(false);
        builder.Property(k => k.IsActive).IsRequired();

        builder.HasIndex(k => k.Slug).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
