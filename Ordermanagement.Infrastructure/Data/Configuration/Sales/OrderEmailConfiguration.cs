using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class OrderEmailConfiguration : IEntityTypeConfiguration<OrderEmail>
{
    public void Configure(EntityTypeBuilder<OrderEmail> builder)
    {
        builder.ToTable("OrderEmails");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Kind).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Resends).IsRequired();
        builder.Property(k => k.Attempts).IsRequired();
        builder.Property(k => k.NextAttemptAt).IsRequired();
        builder.Property(k => k.SentAt).IsRequired(false);
        builder.Property(k => k.LastError).HasMaxLength(500).IsRequired(false);

        builder.HasOne(q => q.Order)
            .WithMany()
            .HasForeignKey(q => q.OrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.Payment)
            .WithMany()
            .HasForeignKey(q => q.PaymentId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        // Each e-mail exists once per order, whatever happens at the same moment
        builder.HasIndex(k => new { k.OrderId, k.Kind }).IsUnique();
        builder.HasIndex(k => new { k.Status, k.NextAttemptAt });

        builder.HasKey(k => k.Id);
    }
}
