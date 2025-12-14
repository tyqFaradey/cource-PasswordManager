using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Interfaces;
using Models;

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
        _entryRepository.Add(NewEntry);
        Back();
    }
    
    [RelayCommand]
    private void Back() => _navigation.NavigateTo<HomeViewModel>();
}