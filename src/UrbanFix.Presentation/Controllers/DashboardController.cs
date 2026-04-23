using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using UrbanFix.Domain.Entities;
using UrbanFix.Domain.Enums;
using UrbanFix.Infrastructure.Persistence.DbContext;

namespace UrbanFix.Presentation.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly UrbanFixDbContext _context;

    public DashboardController(
        UserManager<ApplicationUser> userManager,
        IStringLocalizer<SharedResource> localizer,
        UrbanFixDbContext context)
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
            ViewBag.TotalReports = await _context.Reports.CountAsync(r => r.CitizenId == user.Id);
            ViewBag.PendingReports = await _context.Reports.CountAsync(r =>
                r.CitizenId == user.Id &&
                (r.Status == ReportStatus.Submitted || r.Status == ReportStatus.UnderReview));
            ViewBag.InProgressReports = await _context.Reports.CountAsync(r =>
                r.CitizenId == user.Id && r.Status == ReportStatus.InProgress);
            ViewBag.CompletedReports = await _context.Reports.CountAsync(r =>
                r.CitizenId == user.Id && r.Status == ReportStatus.Completed);
            return View("CitizenDashboard");
        }

        if (role == UserRole.Technician)
        {
            ViewBag.ActiveAssignments = await _context.Assignments.CountAsync(a =>
                a.TechnicianId == user.Id && a.CompletedAt == null);
            ViewBag.InProgressReports = await _context.Assignments.CountAsync(a =>
                a.TechnicianId == user.Id && a.StartedAt != null && a.CompletedAt == null);
            ViewBag.CompletedReports = await _context.Assignments.CountAsync(a =>
                a.TechnicianId == user.Id && a.CompletedAt != null);
            ViewBag.Overdue = await _context.Assignments.CountAsync(a =>
                a.TechnicianId == user.Id &&
                a.CompletedAt == null &&
                a.DueDate != null &&
                a.DueDate < DateTime.UtcNow);
            return View("TechnicianDashboard");
        }

        if (role == UserRole.DistrictManager)
        {
            var districtId = user.DistrictId;
            ViewBag.TotalReports = await _context.Reports.CountAsync(r => r.DistrictId == districtId);
            ViewBag.PendingApprovals = await _context.Reports.CountAsync(r =>
                r.DistrictId == districtId && r.Status == ReportStatus.Submitted);
            ViewBag.Technicians = await _userManager.Users.CountAsync(u => u.DistrictId == districtId);
            ViewBag.CompletedReports = await _context.Reports.CountAsync(r =>
                r.DistrictId == districtId && r.Status == ReportStatus.Completed);
            return View("ManagerDashboard");
        }

        if (role == UserRole.Governor)
        {
            ViewBag.Districts = await _context.Districts.CountAsync();
            ViewBag.TotalReports = await _context.Reports.CountAsync();
            ViewBag.Citizens = await _userManager.Users.CountAsync();
            var completed = await _context.Reports.CountAsync(r => r.Status == ReportStatus.Completed);
            var total = await _context.Reports.CountAsync();
            ViewBag.ResolutionRate = total > 0 ? (int)((completed / (double)total) * 100) : 0;
            return View("GovernorDashboard");
        }

        return View("CitizenDashboard");
    }
}