using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using UrbanFix.Application.Extensions;
using UrbanFix.Domain.Entities;
using UrbanFix.Domain.Enums;
using UrbanFix.Infrastructure.Extensions;
using UrbanFix.Infrastructure.Persistence.DbContext;

var builder = WebApplication.CreateBuilder(args);

// --- Layer registrations ---
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplicationServices();

// --- Localization ---
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddControllersWithViews()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization();

// --- Configure supported cultures ---
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[]
    {
        new CultureInfo("en"),
        new CultureInfo("ar-EG")
    };

    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;

    // Use cookie to persist culture
    options.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider
    {
        CookieName = ".UrbanFix.Culture"
    });
});

builder.Services.AddAntiforgery();

var app = builder.Build();

// --- Middleware pipeline ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Localization middleware
app.UseRequestLocalization();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// --- Seed database ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<UrbanFixDbContext>();
        await context.Database.MigrateAsync();

        // Seed roles
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in UserRole.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Seed categories
        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(
                new Category { NameEn = "Pothole", NameAr = "حفرة", Icon = "bi-exclamation-triangle", ColorHex = "#DC2626", DisplayOrder = 1 },
                new Category { NameEn = "Broken Streetlight", NameAr = "إنارة شوارع معطلة", Icon = "bi-lightbulb", ColorHex = "#F59E0B", DisplayOrder = 2 },
                new Category { NameEn = "Water Leak", NameAr = "تسرب مياه", Icon = "bi-droplet", ColorHex = "#3B82F6", DisplayOrder = 3 },
                new Category { NameEn = "Sewage Issue", NameAr = "مشكلة صرف صحي", Icon = "bi-moisture", ColorHex = "#8B5CF6", DisplayOrder = 4 },
                new Category { NameEn = "Trash Accumulation", NameAr = "تراكم قمامة", Icon = "bi-trash", ColorHex = "#059669", DisplayOrder = 5 },
                new Category { NameEn = "Damaged Road", NameAr = "طريق متضرر", Icon = "bi-sign-turn-right", ColorHex = "#EA580C", DisplayOrder = 6 },
                new Category { NameEn = "Public Infrastructure", NameAr = "بنية تحتية عامة", Icon = "bi-building", ColorHex = "#0D9488", DisplayOrder = 7 },
                new Category { NameEn = "Other", NameAr = "أخرى", Icon = "bi-three-dots", ColorHex = "#6B7280", DisplayOrder = 8 }
            );
            await context.SaveChangesAsync();
        }

        // Seed districts (Aswan)
        if (!await context.Districts.AnyAsync())
        {
            context.Districts.AddRange(
                new District { NameEn = "Aswan City Center", NameAr = "وسط مدينة أسوان" },
                new District { NameEn = "Edfu", NameAr = "إدفو" },
                new District { NameEn = "Kom Ombo", NameAr = "كوم أمبو" },
                new District { NameEn = "Daraw", NameAr = "دراو" },
                new District { NameEn = "Nasr Al-Nuba", NameAr = "نصر النوبة" },
                new District { NameEn = "Abu Simbel", NameAr = "أبو سمبل" }
            );
            await context.SaveChangesAsync();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

app.Run();
