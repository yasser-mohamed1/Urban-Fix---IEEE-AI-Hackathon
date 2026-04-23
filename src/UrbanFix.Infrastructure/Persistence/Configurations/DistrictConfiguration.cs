using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrbanFix.Domain.Entities;

namespace UrbanFix.Infrastructure.Persistence.Configurations;

public class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.NameEn).HasMaxLength(100).IsRequired();
        builder.Property(d => d.NameAr).HasMaxLength(100).IsRequired();
        builder.Property(d => d.Description).HasMaxLength(500);

        builder.HasIndex(d => d.NameEn).IsUnique();
        builder.HasIndex(d => d.NameAr).IsUnique();
    }
}
