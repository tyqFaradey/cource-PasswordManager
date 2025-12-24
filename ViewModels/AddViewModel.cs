using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Interfaces;
using Models;
using Services;
using Utilities;

namespace ViewModels;

public partial class AddViewModel : BaseModifyModel
{
    public string Title => "Новая запись";
    public AddViewModel(
        IEntryRepository entryRepository,
        ICategoryRepository categoryRepository,
        INavigationService navigation,
        GeneratorViewModel generatorViewModel) : base(entryRepository, categoryRepository, navigation, generatorViewModel)
    {
        LoadCategories();
    }
    

    [RelayCommand]
    private void Save()
    {
        NewEntry.CategoryId = CheckCategory(CategoryText);
        NewEntry.Password = Password;
        
        _validation = EntryValidator.Validate(NewEntry.Name, NewEntry.Username, NewEntry.Password);
        if (!_validation.IsValid)
        {
            ShowError(_validation);
            return;
        }
        
        _entryRepository.Add(NewEntry);
        Back();
    }
    
    [RelayCommand]
    private void Back() => _navigation.NavigateTo<HomeViewModel>();
}