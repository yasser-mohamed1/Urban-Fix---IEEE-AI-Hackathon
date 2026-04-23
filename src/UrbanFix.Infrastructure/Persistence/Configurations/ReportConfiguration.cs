using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrbanFix.Domain.Entities;

namespace UrbanFix.Infrastructure.Persistence.Configurations;

public class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Title).HasMaxLength(300).IsRequired();
        builder.Property(r => r.Description).HasMaxLength(2000).IsRequired();
        builder.Property(r => r.RejectionReason).HasMaxLength(1000);
        builder.Property(r => r.AddressStreet).HasMaxLength(300);
        builder.Property(r => r.AddressLandmark).HasMaxLength(300);

        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.Priority);
        builder.HasIndex(r => r.CreatedAt);
        builder.HasIndex(r => new { r.DistrictId, r.Status });

        builder.HasOne(r => r.Citizen)
            .WithMany(u => u.SubmittedReports)
            .HasForeignKey(r => r.CitizenId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Category)
            .WithMany(c => c.Reports)
            .HasForeignKey(r => r.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.District)
            .WithMany(d => d.Reports)
            .HasForeignKey(r => r.DistrictId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
