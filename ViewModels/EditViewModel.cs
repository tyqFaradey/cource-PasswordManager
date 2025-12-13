using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Interfaces;
using Models;

namespace ViewModels;

public partial class EditViewModel : ObservableObject, IPreNavigateInitializable, IPageViewModel
{
    public string Title => "Редактирование";
    
    private readonly IEntryRepository _entryRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly INavigationService _navigation;
    private Entry _originalEntry;
    
    [ObservableProperty] private Entry _newEntry;
    [ObservableProperty] private string _categoryText = string.Empty;

    public ObservableCollection<Category> Categories { get; } = [];


    public EditViewModel(IEntryRepository entryRepository, ICategoryRepository categoryRepository,
        INavigationService navigation)
    {
        _entryRepository = entryRepository;
        _categoryRepository = categoryRepository;
        _navigation = navigation;
    }
    
    public void Init(object parameter)
    {
        if (parameter is not Entry entry) return;
        _originalEntry =  entry;
        NewEntry = entry;
        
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

        _entryRepository.Update(NewEntry);
        Back();
    }
    
    [RelayCommand]
    private void Back() => _navigation.NavigateTo<SurveyViewModel>(_originalEntry);
}