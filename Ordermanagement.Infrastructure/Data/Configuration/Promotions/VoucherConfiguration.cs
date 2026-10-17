using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class VoucherConfiguration : IEntityTypeConfiguration<Voucher>
{
    public void Configure(EntityTypeBuilder<Voucher> builder)
    {
        builder.ToTable("Vouchers", t =>
        {
            t.HasCheckConstraint("CK_Vouchers_InitialAmount", "\"InitialAmount\" > 0");
            t.HasCheckConstraint("CK_Vouchers_Balance", "\"Balance\" >= 0 AND \"Balance\" <= \"InitialAmount\"");
        });

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Code).HasMaxLength(32).IsRequired();
        builder.Property(k => k.Source).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.InitialAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.Balance).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.Currency).HasMaxLength(3).IsRequired();
        builder.Property(k => k.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.ExpiresAt).IsRequired(false);

        // uint + IsRowVersion maps to PostgreSQL's xmin system column (no extra column is created)
        builder.Property(k => k.RowVersion).IsRowVersion();

        builder.HasOne(q => q.OwnerUser)
            .WithMany()
            .HasForeignKey(q => q.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasOne(q => q.Campaign)
            .WithMany(q => q.Vouchers)
            .HasForeignKey(q => q.CampaignId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasOne(q => q.PurchasedInOrder)
            .WithMany()
            .HasForeignKey(q => q.PurchasedInOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasIndex(k => k.Code).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
