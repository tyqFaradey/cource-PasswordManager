using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;


using Interfaces;
using Database;
using Database.Repositories;
using Services;
using ViewModels;
using Views;

namespace Main;

public static class ServiceRegistration
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApplicationServices(HostBuilderContext context)
        {
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<DataBaseInitializeService>();
            services.AddSingleton<SecurityService>();
            services.AddSingleton<SessionContext>();
            
            services.AddTransient<IEntryRepository, EntryRepository>();
            services.AddTransient<ICategoryRepository, CategoryRepository>();
            
            services.AddSingleton<MainWindow>(); 
            services.AddSingleton<MainWindowModel>();
            
            services.AddTransient<RegisterViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<SubscriptionViewModel>();
        
            services.AddTransient<HomeViewModel>();
            services.AddTransient<ListViewModel>();
            services.AddTransient<FilterViewModel>();
            
            services.AddTransient<AddViewModel>();
            services.AddTransient<SurveyViewModel>();
            services.AddTransient<EditViewModel>();
            services.AddTransient<SubscriptionSurveyViewModel>();
            
            services.AddTransient<GeneratorViewModel>();
            
            return services;
        }

        public IServiceCollection AddInfrastructure(IConfiguration configuration)
        {
            services.AddDbContext<MyDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            return services;
        }
    }
}