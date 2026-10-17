using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class ReturnRequestConfiguration : IEntityTypeConfiguration<ReturnRequest>
{
    public void Configure(EntityTypeBuilder<ReturnRequest> builder)
    {
        builder.ToTable("ReturnRequests");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Number).HasDefaultValueSql($"nextval('\"{BabyShopDbContext.ReturnNumbers}\"')").IsRequired();
        builder.Property(k => k.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Resolution).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.CustomerComment).HasMaxLength(1000).IsRequired(false);
        builder.Property(k => k.StaffNote).HasMaxLength(1000).IsRequired(false);
        builder.Property(k => k.ApprovedAmount).HasPrecision(18, 2).IsRequired(false);
        builder.Property(k => k.ReceivedAt).IsRequired(false);

        builder.HasOne(q => q.Order)
            .WithMany()
            .HasForeignKey(q => q.OrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(q => q.StoreCreditVoucher)
            .WithMany()
            .HasForeignKey(q => q.StoreCreditVoucherId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasIndex(k => k.Number).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
