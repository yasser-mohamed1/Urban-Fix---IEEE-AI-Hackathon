namespace UrbanFix.Domain.Entities;

public class ProofOfWork
{
    public int Id { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Foreign key
    public int AssignmentId { get; set; }
    public Assignment Assignment { get; set; } = null!;
}
