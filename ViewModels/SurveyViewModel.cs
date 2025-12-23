using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Interfaces;
using Models;

namespace ViewModels;

public partial class SurveyViewModel(INavigationService navigation, IEntryRepository entryRepository) : ObservableObject, IPageViewModel, IPreNavigateInitializable 
{
    public string Title => "Обзор";
    
    [ObservableProperty] private Entry _currentEntry; 
    
    public void Init(object parameter)
    {
        if (parameter is not Entry entry) return;
        CurrentEntry = entry;
    }
    
    [RelayCommand]
    private void Delete()
    {
        entryRepository.Delete(CurrentEntry.Id);
        ToHome();
    }

    [RelayCommand]
    private void ToEdit() => navigation.NavigateTo<EditViewModel>(CurrentEntry); 
    
    [RelayCommand]
    private void ToHome() => navigation.NavigateTo<HomeViewModel>();

    [RelayCommand]
    private void Copy(string text) => Clipboard.SetText(text);
}