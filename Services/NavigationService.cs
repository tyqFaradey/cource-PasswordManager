using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

using Interfaces;

namespace Services;

public partial class NavigationService(IServiceProvider serviceProvider) : ObservableObject, INavigationService
{
    [ObservableProperty] private ObservableObject _currentView;

    public void NavigateTo<T>() where T : ObservableObject
    {
        var viewModel = serviceProvider.GetRequiredService<T>();
        CurrentView = viewModel;
    }
    
    public void NavigateTo<T>(object parameter) where T : ObservableObject, IPreNavigateInitializable
    {
        var viewModel = serviceProvider.GetRequiredService<T>();
        viewModel.Init(parameter);
        CurrentView = viewModel;
    }
}