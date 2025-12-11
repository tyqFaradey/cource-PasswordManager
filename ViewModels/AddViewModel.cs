using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Interfaces;
using Models;

namespace ViewModels;

public partial class AddViewModel : ObservableObject
{
    private readonly IEntryRepository _entryRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly INavigationService _navigation;
    
    [ObservableProperty] private Entry _newEntry = new Entry();

    public ObservableCollection<Category> Categories { get; } = [];


    public AddViewModel(IEntryRepository entryRepository, ICategoryRepository categoryRepository,
        INavigationService navigation)
    {
        _entryRepository = entryRepository;
        _categoryRepository = categoryRepository;
        _navigation = navigation;
        
        LoadCategories();
    }
    
    
    private void LoadCategories()
    {
        var data = _categoryRepository.GetAll();
        Categories.Clear();
        foreach (var c in data) Categories.Add(c);
    }
    
    [RelayCommand]
    private void Save()
    {
        _entryRepository.Add(NewEntry);
        ToHome();
    }
    
    [RelayCommand]
    private void ToHome() => _navigation.NavigateTo<HomeViewModel>();
}