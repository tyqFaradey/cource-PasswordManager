using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Interfaces;
using Services.Messages;

namespace ViewModels;

public partial class MainWindowModel : ObservableObject, IRecipient<SurveyEntryMessage>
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
        
        WeakReferenceMessenger.Default.Register(this);
    }
    
    public void Receive(SurveyEntryMessage message)
    {
        _navigation.NavigateTo<SurveyViewModel>(message.Value);
    }
}