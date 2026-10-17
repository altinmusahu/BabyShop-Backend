using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class ExternalLoginConfiguration : IEntityTypeConfiguration<ExternalLogin>
{
    public void Configure(EntityTypeBuilder<ExternalLogin> builder)
    {
        builder.ToTable("ExternalLogins");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Provider).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.ProviderKey).HasMaxLength(256).IsRequired();
        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();

        builder.HasOne(q => q.User)
            .WithMany(q => q.ExternalLogins)
            .HasForeignKey(q => q.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasIndex(k => new { k.Provider, k.ProviderKey }).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
