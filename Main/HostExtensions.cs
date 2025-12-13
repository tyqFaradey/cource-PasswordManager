using Database;
using Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Services;
using ViewModels;

namespace Main;

public static class HostExtensions
{
    extension(IHost host)
    {
        public void InitializeDatabase()
        {
            using var scope = host.Services.CreateScope();
            var initializer = scope.ServiceProvider.GetRequiredService<DataBaseInitializeService>();
            initializer.Initialize();
            initializer.SeedData();
        }
        
        public void CheckUser()
        {
            using var scope = host.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MyDbContext>();
            var navigation = scope.ServiceProvider.GetRequiredService<INavigationService>();
            
            var hasUsers = context.AppUser.Any(); 

            if (hasUsers)
            {
                navigation.NavigateTo<LoginViewModel>();
            }
            else
            {
                navigation.NavigateTo<RegisterViewModel>();
            }
        }
        
        
    }
}