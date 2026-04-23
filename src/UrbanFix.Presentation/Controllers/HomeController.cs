using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;


namespace UrbanFix.Presentation.Controllers;

public class HomeController : Controller
{
    private readonly IStringLocalizer<SharedResource> _localizer;

    public HomeController(IStringLocalizer<SharedResource> localizer)
    {
        _localizer = localizer;
    }

    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        ViewData["IsAuthPage"] = true;
        ViewData["Title"] = _localizer["AppName"];
        return View();
    }

    public IActionResult Error()
    {
        ViewData["IsAuthPage"] = true;
        return View();
    }
}
