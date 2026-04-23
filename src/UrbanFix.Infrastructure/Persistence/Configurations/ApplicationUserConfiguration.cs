using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrbanFix.Domain.Entities;

namespace UrbanFix.Infrastructure.Persistence.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(u => u.FullName).HasMaxLength(200).IsRequired();
        builder.Property(u => u.NationalId).HasMaxLength(20);
        builder.Property(u => u.ProfilePhotoPath).HasMaxLength(500);
        builder.Property(u => u.OtpCode).HasMaxLength(10);

        builder.HasIndex(u => u.NationalId).IsUnique().HasFilter("[NationalId] IS NOT NULL");

        builder.HasOne(u => u.District)
            .WithMany(d => d.Users)
            .HasForeignKey(u => u.DistrictId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
