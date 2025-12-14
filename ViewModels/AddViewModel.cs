using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Interfaces;
using Models;

namespace ViewModels;

public partial class AddViewModel : BaseModifyModel, IPageViewModel
{
    public string Title => "Новая запись";
    public AddViewModel(
        IEntryRepository entryRepository,
        ICategoryRepository categoryRepository,
        INavigationService navigation) : base(entryRepository, categoryRepository, navigation)
    {
        LoadCategories();
    }
    

    [RelayCommand]
    private void Save()
    {
        NewEntry.CategoryId = CheckCategory(CategoryText);
        _entryRepository.Add(NewEntry);
        Back();
    }
    
    [RelayCommand]
    private void Back() => _navigation.NavigateTo<HomeViewModel>();
}