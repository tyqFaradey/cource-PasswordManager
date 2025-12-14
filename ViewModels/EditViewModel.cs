using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Interfaces;
using Models;

namespace ViewModels;

public partial class EditViewModel(
    IEntryRepository entryRepository,
    ICategoryRepository categoryRepository,
    INavigationService navigation,
    GeneratorViewModel generatorViewModel)
    : BaseModifyModel(entryRepository, categoryRepository, navigation,
        generatorViewModel), IPreNavigateInitializable
{
    public string Title => "Изменение записи";
    
    private Entry _originalEntry;

    public void Init(object parameter)
    {
        if (parameter is not Entry entry) return;
        _originalEntry = entry;
        NewEntry = entry;
        Password = entry.Password;
        
        LoadCategories();
    }
    
    [RelayCommand]
    private void Save()
    {
        NewEntry.CategoryId = CheckCategory(CategoryText);
        NewEntry.Password = Password;
        _entryRepository.Update(NewEntry);
        _navigation.NavigateTo<SurveyViewModel>(NewEntry);
    }
    
    [RelayCommand]
    private void Back() => _navigation.NavigateTo<SurveyViewModel>(_originalEntry);
}