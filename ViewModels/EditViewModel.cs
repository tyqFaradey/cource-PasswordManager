using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Interfaces;
using Models;

namespace ViewModels;

public partial class EditViewModel : BaseModifyModel, IPreNavigateInitializable
{
    public string Title => "Изменение записи";
    
    private Entry _originalEntry;

    public EditViewModel(
        IEntryRepository entryRepository,
        ICategoryRepository categoryRepository,
        INavigationService navigation,
        GeneratorViewModel generatorViewModel) : base(entryRepository, categoryRepository, navigation, generatorViewModel) { }
    
    public void Init(object parameter)
    {
        if (parameter is not Entry entry) return;
        _originalEntry = entry;
        NewEntry = entry;
        
        LoadCategories();
    }
    
    [RelayCommand]
    private void Save()
    {
        NewEntry.CategoryId = CheckCategory(CategoryText);
        _entryRepository.Update(NewEntry);
        _navigation.NavigateTo<SurveyViewModel>(NewEntry);
    }
    
    [RelayCommand]
    private void Back() => _navigation.NavigateTo<SurveyViewModel>(_originalEntry);
}