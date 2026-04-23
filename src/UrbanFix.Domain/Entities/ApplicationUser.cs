using Microsoft.AspNetCore.Identity;

namespace UrbanFix.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public string? ProfilePhotoPath { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }

    // OTP for email verification
    public string? OtpCode { get; set; }
    public DateTime? OtpExpiresAt { get; set; }
    public bool IsEmailVerified { get; set; }

    // District association (for managers and technicians)
    public int? DistrictId { get; set; }
    public District? District { get; set; }

    // Navigation properties
    public ICollection<Report> SubmittedReports { get; set; } = [];
    public ICollection<Assignment> Assignments { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
}
