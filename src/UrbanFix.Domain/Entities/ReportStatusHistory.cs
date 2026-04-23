using UrbanFix.Domain.Enums;

namespace UrbanFix.Domain.Entities;

public class ReportStatusHistory
{
    public int Id { get; set; }
    public ReportStatus OldStatus { get; set; }
    public ReportStatus NewStatus { get; set; }
    public string? Notes { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    // Who made the change
    public string ChangedByUserId { get; set; } = string.Empty;
    public ApplicationUser ChangedByUser { get; set; } = null!;

    // Foreign key
    public int ReportId { get; set; }
    public Report Report { get; set; } = null!;
}
