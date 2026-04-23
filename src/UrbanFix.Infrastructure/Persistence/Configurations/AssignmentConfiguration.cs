using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrbanFix.Domain.Entities;

namespace UrbanFix.Infrastructure.Persistence.Configurations;

public class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
{
    public void Configure(EntityTypeBuilder<Assignment> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Notes).HasMaxLength(1000);

        builder.HasIndex(a => a.TechnicianId);
        builder.HasIndex(a => a.ReportId).IsUnique(); // One assignment per report

        builder.HasOne(a => a.Report)
            .WithOne(r => r.Assignment)
            .HasForeignKey<Assignment>(a => a.ReportId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Technician)
            .WithMany(u => u.Assignments)
            .HasForeignKey(a => a.TechnicianId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.AssignedByUser)
            .WithMany()
            .HasForeignKey(a => a.AssignedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
