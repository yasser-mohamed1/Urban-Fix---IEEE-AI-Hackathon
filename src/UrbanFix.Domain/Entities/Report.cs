using UrbanFix.Domain.Enums;
using UrbanFix.Domain.ValueObjects;

namespace UrbanFix.Domain.Entities;

public class Report
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ReportStatus Status { get; set; } = ReportStatus.Submitted;
    public ReportPriority Priority { get; set; } = ReportPriority.Medium;
    public bool IsPublic { get; set; } = true;
    public string? RejectionReason { get; set; }

    // Location
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? AddressStreet { get; set; }
    public string? AddressLandmark { get; set; }

    // Foreign keys
    public string CitizenId { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int DistrictId { get; set; }

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }

    // Navigation properties
    public ApplicationUser Citizen { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public District District { get; set; } = null!;
    public ICollection<ReportImage> Images { get; set; } = [];
    public ICollection<ReportStatusHistory> StatusHistory { get; set; } = [];
    public Assignment? Assignment { get; set; }
}
