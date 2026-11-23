using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.Property(k => k.Id).ValueGeneratedNever();

        builder.Property(k => k.CreatedAt).IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Email).HasMaxLength(320).IsRequired();
        builder.Property(k => k.NormalizedEmail).HasMaxLength(320).IsRequired();
        builder.Property(k => k.EmailConfirmed).IsRequired();
        builder.Property(k => k.PasswordHash).HasMaxLength(512).IsRequired(false);
        builder.Property(k => k.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(k => k.LastName).HasMaxLength(100).IsRequired();
        builder.Property(k => k.PhoneNumber).HasMaxLength(32).IsRequired(false);
        builder.Property(k => k.PreferredLanguage).HasMaxLength(2).IsRequired();
        builder.Property(k => k.Role).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.MarketingConsent).IsRequired();
        builder.Property(k => k.MarketingConsentAt).IsRequired(false);
        builder.Property(k => k.LastLoginAt).IsRequired(false);
        builder.Property(k => k.PaymentProviderCustomerId).HasMaxLength(128).IsRequired(false);
        builder.Property(k => k.IsDeleted).IsRequired();
        builder.Property(k => k.DeletedAt).IsRequired(false);

        builder.HasIndex(k => k.NormalizedEmail).IsUnique();

        builder.HasOne(k => k.Supplier)
                    .WithMany(v => v.Users)
                        .HasForeignKey(k => k.SupplierId)
                            .OnDelete(DeleteBehavior.Cascade);

        builder.HasKey(k => k.Id);
    }
}
