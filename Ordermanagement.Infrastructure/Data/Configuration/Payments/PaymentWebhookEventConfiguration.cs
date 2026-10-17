using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class PaymentWebhookEventConfiguration : IEntityTypeConfiguration<PaymentWebhookEvent>
{
    public void Configure(EntityTypeBuilder<PaymentWebhookEvent> builder)
    {
        builder.ToTable("PaymentWebhookEvents");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Provider).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.EventId).HasMaxLength(128).IsRequired();
        builder.Property(k => k.EventType).HasMaxLength(128).IsRequired();
        builder.Property(k => k.Payload).IsRequired();
        builder.Property(k => k.ReceivedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.ProcessedAt).IsRequired(false);
        builder.Property(k => k.Error).HasMaxLength(2000).IsRequired(false);

        builder.HasIndex(k => new { k.Provider, k.EventId }).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
