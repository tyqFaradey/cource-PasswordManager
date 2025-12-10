using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Services;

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
        
        
    }
}