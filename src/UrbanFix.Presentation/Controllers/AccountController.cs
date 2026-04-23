using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using UrbanFix.Application.DTOs.Auth;
using UrbanFix.Application.Interfaces;
using UrbanFix.Infrastructure.Persistence.DbContext;


namespace UrbanFix.Presentation.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _authService;
    private readonly UrbanFixDbContext _context;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public AccountController(
        IAuthService authService,
        UrbanFixDbContext context,
        IStringLocalizer<SharedResource> localizer)
    {
        _authService = authService;
        _context = context;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Register()
    {
        ViewData["IsAuthPage"] = true;
        ViewData["Title"] = _localizer["Register"];
        await LoadDropdowns();
        return View(new RegisterDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterDto model)
    {
        ViewData["IsAuthPage"] = true;
        ViewData["Title"] = _localizer["Register"];

        if (!ModelState.IsValid)
        {
            await LoadDropdowns();
            return View(model);
        }

        var result = await _authService.RegisterAsync(model);

        if (!result.Succeeded && !result.RequiresOtpVerification)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error);
            if (result.Message is not null)
                ModelState.AddModelError(string.Empty, result.Message);
            await LoadDropdowns();
            return View(model);
        }

        if (result.RequiresOtpVerification)
        {
            TempData["OtpEmail"] = result.Email;
            TempData["OtpMessage"] = result.Message;
            return RedirectToAction("VerifyOtp");
        }

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult Login()
    {
        ViewData["IsAuthPage"] = true;
        ViewData["Title"] = _localizer["Login"];
        return View(new LoginDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto model)
    {
        ViewData["IsAuthPage"] = true;
        ViewData["Title"] = _localizer["Login"];

        if (!ModelState.IsValid)
            return View(model);

        var result = await _authService.LoginAsync(model);

        if (result.RequiresOtpVerification)
        {
            TempData["OtpEmail"] = result.Email;
            TempData["OtpMessage"] = result.Message;
            return RedirectToAction("VerifyOtp");
        }

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Login failed.");
            return View(model);
        }

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult VerifyOtp()
    {
        var email = TempData["OtpEmail"] as string;
        if (string.IsNullOrEmpty(email))
            return RedirectToAction("Login");

        ViewData["IsAuthPage"] = true;
        ViewData["Title"] = _localizer["VerifyEmail"];
        ViewData["OtpMessage"] = TempData["OtpMessage"];

        return View(new OtpVerificationDto { Email = email });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyOtp(OtpVerificationDto model)
    {
        ViewData["IsAuthPage"] = true;
        ViewData["Title"] = _localizer["VerifyEmail"];

        if (!ModelState.IsValid)
            return View(model);

        var result = await _authService.VerifyOtpAsync(model);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Verification failed.");
            return View(model);
        }

        TempData["SuccessMessage"] = result.Message;
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendOtp(string email)
    {
        var result = await _authService.ResendOtpAsync(email);
        TempData["OtpEmail"] = email;
        TempData["OtpMessage"] = result.Message;
        return RedirectToAction("VerifyOtp");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied()
    {
        ViewData["IsAuthPage"] = true;
        return View();
    }

    private async Task LoadDropdowns()
    {
        var isArabic = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
        var districts = await _context.Districts
            .AsNoTracking()
            .Where(d => d.IsActive)
            .OrderBy(d => d.NameEn)
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = isArabic ? d.NameAr : d.NameEn
            })
            .ToListAsync();

        ViewBag.Districts = districts;
    }
}
