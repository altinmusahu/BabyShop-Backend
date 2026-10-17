using BabyShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BabyShop.Infrastructure.Data.Configuration;

public class AgeRangesConfiguration : IEntityTypeConfiguration<AgeRanges>
{
    public void Configure(EntityTypeBuilder<AgeRanges> builder)
    {
        builder.ToTable("AgeRanges", t =>
            t.HasCheckConstraint("CK_AgeRanges_Months", "\"MinMonths\" >= 0 AND \"MaxMonths\" >= \"MinMonths\""));

        builder.Property(k => k.Id).ValueGeneratedOnAdd();

        builder.Property(k => k.Code).HasMaxLength(50).IsRequired();
        builder.Property(k => k.Label).HasMaxLength(100).IsRequired(false);
        builder.Property(k => k.MinMonths).IsRequired();
        builder.Property(k => k.MaxMonths).IsRequired();
        builder.Property(k => k.SizeLabel).HasMaxLength(50).IsRequired(false);
        builder.Property(k => k.SortOrder).IsRequired();

        builder.HasIndex(k => k.Code).IsUnique();

        builder.HasKey(k => k.Id);
    }
}
