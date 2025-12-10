using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Services;

namespace Main;

public static class HostExtensions
{
    public static  DataBaseInitializeService GetScope(IHost host)
    {
        using var scope = host.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<DataBaseInitializeService>();
    }
    
    extension(IHost host)
    {
        public void InitializeDatabase()
        {
            GetScope(host).Initialize();
        }

        public void SeedDatabase()
        {
            GetScope(host).SeedData();
        }
    }
}