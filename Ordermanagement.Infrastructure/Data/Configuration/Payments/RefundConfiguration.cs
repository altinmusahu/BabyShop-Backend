using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class RefundConfiguration : IEntityTypeConfiguration<Refund>
{
    public void Configure(EntityTypeBuilder<Refund> builder)
    {
        builder.ToTable("Refunds", t =>
            t.HasCheckConstraint("CK_Refunds_Amount", "\"Amount\" > 0"));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Amount).HasPrecision(18, 2).IsRequired();
        builder.Property(k => k.Reason).HasMaxLength(500).IsRequired(false);
        builder.Property(k => k.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.ProviderRefundId).HasMaxLength(128).IsRequired(false);
        builder.Property(k => k.ProcessedAt).IsRequired(false);
        builder.Property(k => k.CreatedByUserId).IsRequired(false);

        builder.HasOne(q => q.Payment)
            .WithMany(q => q.Refunds)
            .HasForeignKey(q => q.PaymentId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.ReturnRequest)
            .WithMany()
            .HasForeignKey(q => q.ReturnRequestId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasKey(k => k.Id);
    }
}
