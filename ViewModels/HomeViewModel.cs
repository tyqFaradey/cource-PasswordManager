using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Interfaces;

namespace ViewModels;

public partial class HomeViewModel(INavigationService navigation, ListViewModel listViewModel)
    : ObservableObject, IPageViewModel
{
    public string Title => "Список";
    public ListViewModel InnerListViewModel { get; } = listViewModel;
    
    
    [RelayCommand]
    private void ToAdding()
    {
        navigation.NavigateTo<AddViewModel>();
    }
    
    [RelayCommand]
    private void ToGenerator()
    {
        navigation.NavigateTo<GeneratorViewModel>();
    }
}