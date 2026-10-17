using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class UserDocumentConfiguration : IEntityTypeConfiguration<UserDocument>
{
    public void Configure(EntityTypeBuilder<UserDocument> builder)
    {
        builder.ToTable("UserDocuments");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.CreatedAt).HasDefaultValueSql("now()").IsRequired();
        builder.Property(k => k.UpdatedAt).IsRequired(false);
        builder.Property(k => k.Type).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.FileName).HasMaxLength(255).IsRequired();
        builder.Property(k => k.ContentType).HasMaxLength(100).IsRequired();
        builder.Property(k => k.SizeBytes).IsRequired();
        builder.Property(k => k.StorageKey).HasMaxLength(512).IsRequired();
        builder.Property(k => k.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(k => k.ReviewedByUserId).IsRequired(false);
        builder.Property(k => k.ReviewedAt).IsRequired(false);
        builder.Property(k => k.RejectionReason).HasMaxLength(500).IsRequired(false);
        builder.Property(k => k.DeleteAfter).IsRequired(false);

        builder.HasOne(q => q.User)
            .WithMany(q => q.Documents)
            .HasForeignKey(q => q.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasKey(k => k.Id);
    }
}
