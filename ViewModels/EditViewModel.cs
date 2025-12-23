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
    private Entry _originalEntry;

    public void Init(object parameter)
    {
        if (parameter is not Entry entry) return;
        _originalEntry = new Entry
        {
            Name = entry.Name,
            CategoryId = entry.CategoryId,
            Username =  entry.Username,
            Password = entry.Password,
            Email = entry.Email,    
            URL = entry.URL,
        };
        NewEntry = entry;
        Password = entry.Password;
        
        LoadCategories();
    }
    
    [RelayCommand]
    private void Save()
    {
        NewEntry.CategoryId = CheckCategory(CategoryText);
        NewEntry.Password = Password;
        NewEntry.ModifyingDate = DateOnly.FromDateTime(DateTime.Now);
        _entryRepository.Update(NewEntry);
        _navigation.NavigateTo<SurveyViewModel>(NewEntry);
    }
    
    [RelayCommand]
    private void Back() => _navigation.NavigateTo<SurveyViewModel>(_originalEntry);
}