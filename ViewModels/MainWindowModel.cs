using CommunityToolkit.Mvvm.ComponentModel;

using Interfaces;

namespace ViewModels;

public partial class MainWindowModel : ObservableObject
{
    private readonly INavigationService _navigation;
    public ObservableObject CurrentView => _navigation.CurrentView;
    
    public MainWindowModel(INavigationService navigation)
    {
        _navigation = navigation;
        
        _navigation.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(INavigationService.CurrentView))
            {
                OnPropertyChanged(nameof(CurrentView));
            }
        };
        
        _navigation.NavigateTo<HomeViewModel>();
    }
}