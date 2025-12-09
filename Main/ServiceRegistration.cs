using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Interfaces;
using Services;

namespace Main;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, HostBuilderContext context)
    {
        services.AddSingleton<INavigationService, NavigationService>();
        
        return services;
    }
}