using System.IO;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ViewModels;
using Views;

namespace Main;

public partial class App
{
    private static IHost? AppHost { get; set; }
    
    public App()
    {
        AppHost = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((config) =>
            {
                config.SetBasePath(Directory.GetCurrentDirectory());
                config.AddJsonFile("Settings.json", optional: false, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                services.AddApplicationServices(context);
                services.AddInfrastructure(context.Configuration);
            })
            .Build();
    }
    
    protected override void OnStartup(StartupEventArgs e)
    {
        AppHost!.StartAsync().GetAwaiter().GetResult();
        
        
        AppHost.InitializeDatabase();
        AppHost.SeedDatabase();
        

        var mainView = AppHost.Services.GetRequiredService<MainWindow>();
        var mainViewModel = AppHost.Services.GetRequiredService<MainWindowModel>();
        mainView.DataContext = mainViewModel;
        mainView.Show();

        base.OnStartup(e);
    }
    
    protected override void OnExit(ExitEventArgs e)
    {
        AppHost!.StopAsync().GetAwaiter().GetResult();
        AppHost.Dispose();
        base.OnExit(e);
    }
}