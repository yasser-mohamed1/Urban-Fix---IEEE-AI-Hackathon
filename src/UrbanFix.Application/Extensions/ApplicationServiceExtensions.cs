using Microsoft.Extensions.DependencyInjection;
using UrbanFix.Application.Interfaces;
using UrbanFix.Application.Services;

namespace UrbanFix.Application.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
