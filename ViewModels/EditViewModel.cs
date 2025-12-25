using CommunityToolkit.Mvvm.Input;
using Interfaces;
using Models;
using Utilities;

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
            Category = entry.Category,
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
        
        _validation = EntryValidator.Validate(NewEntry.Name, NewEntry.Username, NewEntry.Password);

        if (!_validation.IsValid)
        {
            ShowError(_validation);
            return;
        }
        
        _entryRepository.Update(NewEntry);
        _navigation.NavigateTo<SurveyViewModel>(NewEntry);
    }
    
    [RelayCommand]
    private void Back() => _navigation.NavigateTo<SurveyViewModel>(_originalEntry);
}