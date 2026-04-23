namespace UrbanFix.Domain.Entities;

public class Assignment
{
    public int Id { get; set; }
    public string? Notes { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? DueDate { get; set; }

    // Foreign keys
    public int ReportId { get; set; }
    public string TechnicianId { get; set; } = string.Empty;
    public string AssignedByUserId { get; set; } = string.Empty;

    // Navigation
    public Report Report { get; set; } = null!;
    public ApplicationUser Technician { get; set; } = null!;
    public ApplicationUser AssignedByUser { get; set; } = null!;
    public ICollection<ProofOfWork> ProofsOfWork { get; set; } = [];
}
