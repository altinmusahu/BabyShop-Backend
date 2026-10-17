using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("Addresses");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Label).HasMaxLength(60).IsRequired(false);
        builder.Property(k => k.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(k => k.LastName).HasMaxLength(100).IsRequired();
        builder.Property(k => k.Company).HasMaxLength(150).IsRequired(false);
        builder.Property(k => k.Street).HasMaxLength(200).IsRequired();
        builder.Property(k => k.HouseNumber).HasMaxLength(20).IsRequired(false);
        builder.Property(k => k.AddressLine2).HasMaxLength(200).IsRequired(false);
        builder.Property(k => k.PostalCode).HasMaxLength(16).IsRequired();
        builder.Property(k => k.City).HasMaxLength(100).IsRequired();
        builder.Property(k => k.Canton).HasMaxLength(2).IsRequired(false);
        builder.Property(k => k.CountryCode).HasMaxLength(2).IsRequired();
        builder.Property(k => k.PhoneNumber).HasMaxLength(32).IsRequired(false);
        builder.Property(k => k.IsDefaultShipping).IsRequired();
        builder.Property(k => k.IsDefaultBilling).IsRequired();

        builder.HasOne(q => q.User)
            .WithMany(q => q.Addresses)
            .HasForeignKey(q => q.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasKey(k => k.Id);
    }
}
