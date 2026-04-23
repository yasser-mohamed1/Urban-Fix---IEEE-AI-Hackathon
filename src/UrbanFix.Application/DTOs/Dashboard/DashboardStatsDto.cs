namespace UrbanFix.Application.DTOs.Dashboard;

public class DashboardStatsDto
{
    public int TotalReports { get; set; }
    public int PendingReports { get; set; }
    public int InProgressReports { get; set; }
    public int CompletedReports { get; set; }
    public int RejectedReports { get; set; }
    public int CriticalReports { get; set; }
    public int UnreadNotifications { get; set; }

    // For technicians
    public int ActiveAssignments { get; set; }
    public int CompletedAssignments { get; set; }

    // For managers
    public int TechniciansInDistrict { get; set; }
    public int PendingApprovals { get; set; }

    // For governor
    public int TotalDistricts { get; set; }
    public int TotalCitizens { get; set; }
    public int TotalTechnicians { get; set; }

    // Recent activity
    public List<RecentActivityDto> RecentActivity { get; set; } = [];
}

public class RecentActivityDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusColor { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? ActionUrl { get; set; }
}
