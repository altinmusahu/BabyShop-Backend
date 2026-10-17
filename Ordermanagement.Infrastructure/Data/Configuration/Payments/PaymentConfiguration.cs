using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments", t =>
            t.HasCheckConstraint("CK_Payments_Amounts", "\"Amount\" > 0 AND \"RefundedAmount\" >= 0 AND \"RefundedAmount\" <= \"Amount\""));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Provider).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Method).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Amount).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.RefundedAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.Currency).HasMaxLength(3).IsRequired();
        builder.Property(k => k.ProviderPaymentId).HasMaxLength(128).IsRequired(false);
        builder.Property(k => k.ProviderStatus).HasMaxLength(64).IsRequired(false);
        builder.Property(k => k.FailureCode).HasMaxLength(64).IsRequired(false);
        builder.Property(k => k.FailureMessage).HasMaxLength(500).IsRequired(false);
        builder.Property(k => k.CardBrand).HasMaxLength(32).IsRequired(false);
        builder.Property(k => k.CardLast4).HasMaxLength(4).IsRequired(false);
        builder.Property(k => k.AuthorizedAt).IsRequired(false);
        builder.Property(k => k.CapturedAt).IsRequired(false);

        builder.HasOne(q => q.Order)
            .WithMany(q => q.Payments)
            .HasForeignKey(q => q.OrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasIndex(k => new { k.Provider, k.ProviderPaymentId }).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
