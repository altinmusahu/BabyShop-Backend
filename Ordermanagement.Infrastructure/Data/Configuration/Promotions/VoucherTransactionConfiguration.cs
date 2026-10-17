using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class VoucherTransactionConfiguration : IEntityTypeConfiguration<VoucherTransaction>
{
    public void Configure(EntityTypeBuilder<VoucherTransaction> builder)
    {
        builder.ToTable("VoucherTransactions", t =>
            t.HasCheckConstraint("CK_VoucherTransactions_BalanceAfter", "\"BalanceAfter\" >= 0"));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Type).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Amount).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.BalanceAfter).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.Note).HasMaxLength(500).IsRequired(false);
        builder.Property(k => k.CreatedByUserId).IsRequired(false);
        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();

        builder.HasOne(q => q.Voucher)
            .WithMany(q => q.Transactions)
            .HasForeignKey(q => q.VoucherId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.Order)
            .WithMany()
            .HasForeignKey(q => q.OrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasKey(k => k.Id);
    }
}
