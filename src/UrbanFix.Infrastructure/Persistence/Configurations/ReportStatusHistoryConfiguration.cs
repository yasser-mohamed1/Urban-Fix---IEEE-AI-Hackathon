using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrbanFix.Domain.Entities;

namespace UrbanFix.Infrastructure.Persistence.Configurations;

public class ReportStatusHistoryConfiguration : IEntityTypeConfiguration<ReportStatusHistory>
{
    public void Configure(EntityTypeBuilder<ReportStatusHistory> builder)
    {
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Notes).HasMaxLength(1000);

        builder.HasIndex(h => h.ReportId);
        builder.HasIndex(h => h.ChangedAt);

        builder.HasOne(h => h.Report)
            .WithMany(r => r.StatusHistory)
            .HasForeignKey(h => h.ReportId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(h => h.ChangedByUser)
            .WithMany()
            .HasForeignKey(h => h.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
