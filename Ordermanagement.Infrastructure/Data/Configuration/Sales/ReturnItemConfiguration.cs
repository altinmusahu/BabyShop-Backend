using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class ReturnItemConfiguration : IEntityTypeConfiguration<ReturnItem>
{
    public void Configure(EntityTypeBuilder<ReturnItem> builder)
    {
        builder.ToTable("ReturnItems", t =>
            t.HasCheckConstraint("CK_ReturnItems_Quantity", "\"Quantity\" > 0"));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Quantity).IsRequired();
        builder.Property(k => k.Reason).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.Restock).IsRequired();

        builder.HasOne(q => q.ReturnRequest)
            .WithMany(q => q.Items)
            .HasForeignKey(q => q.ReturnRequestId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(q => q.OrderItem)
            .WithMany()
            .HasForeignKey(q => q.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasKey(k => k.Id);
    }
}
