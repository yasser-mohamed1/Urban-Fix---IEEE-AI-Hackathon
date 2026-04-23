namespace UrbanFix.Domain.Entities;

public class District
{
    public int Id { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<ApplicationUser> Users { get; set; } = [];
    public ICollection<Report> Reports { get; set; } = [];
}
