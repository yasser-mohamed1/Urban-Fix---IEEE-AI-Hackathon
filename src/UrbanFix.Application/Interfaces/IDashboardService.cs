using UrbanFix.Application.DTOs.Dashboard;

namespace UrbanFix.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetCitizenStatsAsync(string userId, CancellationToken cancellationToken = default);
    Task<DashboardStatsDto> GetTechnicianStatsAsync(string userId, CancellationToken cancellationToken = default);
    Task<DashboardStatsDto> GetManagerStatsAsync(int districtId, CancellationToken cancellationToken = default);
    Task<DashboardStatsDto> GetGovernorStatsAsync(CancellationToken cancellationToken = default);
}
