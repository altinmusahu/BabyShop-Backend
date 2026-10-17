using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
    {
        builder.ToTable("OrderStatusHistory");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.FromStatus).HasConversion<string>().HasMaxLength(32).IsRequired(false);
        builder.Property(k => k.ToStatus).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Note).HasMaxLength(500).IsRequired(false);
        builder.Property(k => k.ChangedByUserId).IsRequired(false);
        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();

        builder.HasOne(q => q.Order)
            .WithMany(q => q.StatusHistory)
            .HasForeignKey(q => q.OrderId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasKey(k => k.Id);
    }
}
