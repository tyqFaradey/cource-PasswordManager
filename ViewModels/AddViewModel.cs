using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Interfaces;
using Models;

namespace ViewModels;

public partial class AddViewModel : ObservableObject, IPageViewModel
{
    public string Title => "Новая запись";
    
    private readonly IEntryRepository _entryRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly INavigationService _navigation;
    
    [ObservableProperty] private Entry _newEntry = new Entry();
    [ObservableProperty] private string _categoryText = string.Empty;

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
        CategoryText = Categories[NewEntry.CategoryId].Name;
    }
    
    [RelayCommand]
    private void Save()
    {
        if (!string.IsNullOrWhiteSpace(CategoryText))
        {
            var existingCategory = Categories.FirstOrDefault(c => 
                c.Name.Equals(CategoryText.Trim(), StringComparison.OrdinalIgnoreCase));

            if (existingCategory != null)
            {
                NewEntry.CategoryId = existingCategory.Id;
            }
            else
            {
                var newCategory = new Category { Name = CategoryText.Trim() };
                var newCategoryId = _categoryRepository.Add(newCategory);
            
                NewEntry.CategoryId = newCategoryId;
            }
        }
        else
        {
            NewEntry.CategoryId = 0;
        }

        _entryRepository.Add(NewEntry);
        Back();
    }
    
    [RelayCommand]
    private void Back() => _navigation.NavigateTo<HomeViewModel>();
}