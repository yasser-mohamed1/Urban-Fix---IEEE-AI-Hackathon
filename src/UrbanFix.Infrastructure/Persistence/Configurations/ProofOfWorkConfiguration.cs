using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrbanFix.Domain.Entities;

namespace UrbanFix.Infrastructure.Persistence.Configurations;

public class ProofOfWorkConfiguration : IEntityTypeConfiguration<ProofOfWork>
{
    public void Configure(EntityTypeBuilder<ProofOfWork> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.ImagePath).HasMaxLength(500).IsRequired();
        builder.Property(p => p.FileName).HasMaxLength(255).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(1000);

        builder.HasOne(p => p.Assignment)
            .WithMany(a => a.ProofsOfWork)
            .HasForeignKey(p => p.AssignmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
