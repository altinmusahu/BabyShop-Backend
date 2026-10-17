using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
{
    public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        builder.ToTable("PurchaseOrders");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Number).HasDefaultValueSql($"nextval('\"{BabyShopDbContext.PurchaseOrderNumbers}\"')").IsRequired();
        builder.Property(k => k.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Currency).HasMaxLength(3).IsRequired();
        builder.Property(k => k.TotalCost).HasPrecision(18, 4).IsRequired();
        builder.Property(k => k.OrderedAt).IsRequired(false);
        builder.Property(k => k.ExpectedDate).IsRequired(false);
        builder.Property(k => k.ReceivedAt).IsRequired(false);
        builder.Property(k => k.Notes).HasMaxLength(2000).IsRequired(false);
        builder.Property(k => k.CreatedByUserId).IsRequired(false);

        builder.HasOne(q => q.Supplier)
            .WithMany(q => q.PurchaseOrders)
            .HasForeignKey(q => q.SupplierId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasIndex(k => k.Number).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
