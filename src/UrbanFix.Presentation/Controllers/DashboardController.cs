using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using UrbanFix.Domain.Entities;
using UrbanFix.Domain.Enums;


namespace UrbanFix.Presentation.Controllers;

// [Authorize]
public class DashboardController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly UrbanFix.Infrastructure.Persistence.DbContext.UrbanFixDbContext _context;

    public DashboardController(
        UserManager<ApplicationUser> userManager,
        IStringLocalizer<SharedResource> localizer,
        UrbanFix.Infrastructure.Persistence.DbContext.UrbanFixDbContext context)
    {
        _userManager = userManager;
        _localizer = localizer;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction("Login", "Account");

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? UserRole.Citizen;

        ViewData["ActiveNav"] = "Dashboard";
        ViewData["PageTitle"] = _localizer["Nav_Dashboard"];
        ViewData["UserName"] = user.FullName;
        ViewData["UserRole"] = role;

        if (role == UserRole.Citizen)
        {
            ViewBag.TotalReports = _context.Reports.Count(r => r.CitizenId == user.Id);
            ViewBag.PendingReports = _context.Reports.Count(r => r.CitizenId == user.Id && (r.Status == ReportStatus.Submitted || r.Status == ReportStatus.UnderReview));
            ViewBag.InProgressReports = _context.Reports.Count(r => r.CitizenId == user.Id && r.Status == ReportStatus.InProgress);
            ViewBag.CompletedReports = _context.Reports.Count(r => r.CitizenId == user.Id && r.Status == ReportStatus.Completed);
            return View("CitizenDashboard");
        }
        else if (role == UserRole.Technician)
        {
            ViewBag.ActiveAssignments = _context.Assignments.Count(a => a.TechnicianId == user.Id && a.CompletedAt == null);
            ViewBag.InProgressReports = _context.Assignments.Count(a => a.TechnicianId == user.Id && a.StartedAt != null && a.CompletedAt == null);
            ViewBag.CompletedReports = _context.Assignments.Count(a => a.TechnicianId == user.Id && a.CompletedAt != null);
            ViewBag.Overdue = _context.Assignments.Count(a => a.TechnicianId == user.Id && a.CompletedAt == null && a.DueDate != null && a.DueDate < DateTime.UtcNow);
            return View("TechnicianDashboard");
        }
        else if (role == UserRole.DistrictManager)
        {
            var districtId = user.DistrictId;
            ViewBag.TotalReports = _context.Reports.Count(r => r.DistrictId == districtId);
            ViewBag.PendingApprovals = _context.Reports.Count(r => r.DistrictId == districtId && r.Status == ReportStatus.Submitted);
            ViewBag.Technicians = _userManager.Users.Count(u => u.DistrictId == districtId);
            ViewBag.CompletedReports = _context.Reports.Count(r => r.DistrictId == districtId && r.Status == ReportStatus.Completed);
            return View("ManagerDashboard");
        }
        else if (role == UserRole.Governor)
        {
            ViewBag.Districts = _context.Districts.Count();
            ViewBag.TotalReports = _context.Reports.Count();
            ViewBag.Citizens = _userManager.Users.Count();
            var completed = _context.Reports.Count(r => r.Status == ReportStatus.Completed);
            var total = _context.Reports.Count();
            ViewBag.ResolutionRate = total > 0 ? (int)((completed / (double)total) * 100) : 0;
            return View("GovernorDashboard");
        }

        return View("CitizenDashboard");
    }
}
