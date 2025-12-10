using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Interfaces;
using Services;
using ViewModels;
using Views;

namespace Main;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, HostBuilderContext context)
    {
        services.AddSingleton<INavigationService, NavigationService>();
        
        services.AddSingleton<MainWindow>(); 
        services.AddSingleton<MainWindowModel>();
        
        services.AddTransient<HomeViewModel>();
        services.AddTransient<ListViewModel>();
        
        return services;
    }
}