using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class VoucherCampaignConfiguration : IEntityTypeConfiguration<VoucherCampaign>
{
    public void Configure(EntityTypeBuilder<VoucherCampaign> builder)
    {
        builder.ToTable("VoucherCampaigns", t =>
        {
            t.HasCheckConstraint("CK_VoucherCampaigns_Amount", "\"VoucherAmount\" > 0");
            t.HasCheckConstraint("CK_VoucherCampaigns_Issued", "\"MaxVouchers\" IS NULL OR \"IssuedCount\" <= \"MaxVouchers\"");
        });

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Name).HasMaxLength(150).IsRequired();
        builder.Property(k => k.Description).HasMaxLength(1000).IsRequired(false);
        builder.Property(k => k.ClaimCode).HasMaxLength(32).IsRequired(false);
        builder.Property(k => k.VoucherAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.MaxVouchers).IsRequired(false);
        builder.Property(k => k.IssuedCount).IsRequired();
        builder.Property(k => k.MaxPerUser).IsRequired();
        builder.Property(k => k.RequiredDocumentType).HasConversion<string>().HasMaxLength(32).IsRequired(false);
        builder.Property(k => k.StartsAt).IsRequired();
        builder.Property(k => k.EndsAt).IsRequired(false);
        builder.Property(k => k.VoucherValidityDays).IsRequired(false);
        builder.Property(k => k.IsActive).IsRequired();
        builder.Property(k => k.RowVersion).IsRowVersion();

        builder.HasIndex(k => k.ClaimCode).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
