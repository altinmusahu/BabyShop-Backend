using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Suppliers");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Name).HasMaxLength(200).IsRequired();
        builder.Property(k => k.ContactName).HasMaxLength(150).IsRequired(false);
        builder.Property(k => k.Email).HasMaxLength(320).IsRequired(false);
        builder.Property(k => k.PhoneNumber).HasMaxLength(32).IsRequired(false);
        builder.Property(k => k.Website).HasMaxLength(512).IsRequired(false);
        builder.Property(k => k.VatNumber).HasMaxLength(32).IsRequired(false);
        builder.Property(k => k.Street).HasMaxLength(200).IsRequired(false);
        builder.Property(k => k.PostalCode).HasMaxLength(16).IsRequired(false);
        builder.Property(k => k.City).HasMaxLength(100).IsRequired(false);
        builder.Property(k => k.CountryCode).HasMaxLength(2).IsRequired();
        builder.Property(k => k.Currency).HasMaxLength(3).IsRequired();
        builder.Property(k => k.PaymentTermsDays).IsRequired();
        builder.Property(k => k.DefaultLeadTimeDays).IsRequired(false);
        builder.Property(k => k.Notes).HasMaxLength(2000).IsRequired(false);
        builder.Property(k => k.IsActive).IsRequired();
        builder.Property(k => k.IsDeleted).IsRequired();
        builder.Property(k => k.DeletedAt).IsRequired(false);

        builder.HasKey(k => k.Id);
    }
}
