using Accessibility;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Interfaces;
using Services.Messages;

namespace ViewModels;

public partial class MainWindowModel : ObservableObject, IRecipient<SurveyEntryMessage>
{
    [ObservableProperty] private string _windowTitle;
    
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
                Console.WriteLine(CurrentView.ToString().Split('.')[1]);
            }
        };
        
        _navigation.NavigateTo<RegisterViewModel>();
        
        WeakReferenceMessenger.Default.Register(this);
    }
    
    public void Receive(SurveyEntryMessage message)
    {
        _navigation.NavigateTo<SurveyViewModel>(message.Value);
    }
}

