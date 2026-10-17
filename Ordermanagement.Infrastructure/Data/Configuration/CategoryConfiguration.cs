using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordermanagement.Domain.Entities;

namespace BabyShop.Infrastructure.Data.Configuration;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.SortOrder).IsRequired();
        builder.Property(k => k.IsActive).IsRequired();
        builder.Property(k => k.FileUrl).HasMaxLength(2048).IsRequired(false);

        builder.HasKey(k => k.Id);
    }
}
