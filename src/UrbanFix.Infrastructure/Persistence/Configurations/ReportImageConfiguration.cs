using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrbanFix.Domain.Entities;

namespace UrbanFix.Infrastructure.Persistence.Configurations;

public class ReportImageConfiguration : IEntityTypeConfiguration<ReportImage>
{
    public void Configure(EntityTypeBuilder<ReportImage> builder)
    {
        builder.HasKey(ri => ri.Id);
        builder.Property(ri => ri.FilePath).HasMaxLength(500).IsRequired();
        builder.Property(ri => ri.FileName).HasMaxLength(255).IsRequired();
        builder.Property(ri => ri.ContentType).HasMaxLength(100).IsRequired();

        builder.HasOne(ri => ri.Report)
            .WithMany(r => r.Images)
            .HasForeignKey(ri => ri.ReportId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
