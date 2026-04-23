namespace UrbanFix.Domain.Entities;

public class ReportImage
{
    public int Id { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Foreign key
    public int ReportId { get; set; }
    public Report Report { get; set; } = null!;
}
