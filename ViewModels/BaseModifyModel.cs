using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Interfaces;
using MaterialDesignThemes.Wpf;
using Models;

namespace ViewModels;

public partial class BaseModifyModel : ObservableObject, IPageViewModel
{
    public string Title => "";
    
    public GeneratorViewModel InnerGeneratorViewModel { get; }
    [ObservableProperty] private bool _isGeneratorVisible = false;

    protected readonly IEntryRepository _entryRepository;
    protected readonly ICategoryRepository _categoryRepository;
    protected readonly INavigationService _navigation;
    
    [ObservableProperty] private Entry _newEntry = new Entry();
    [ObservableProperty] private string _categoryText = string.Empty;

    public ObservableCollection<Category> Categories { get; } = [];

    protected BaseModifyModel(IEntryRepository entryRepository, ICategoryRepository categoryRepository,
        INavigationService navigation, GeneratorViewModel generatorViewModel)
    {
        _entryRepository = entryRepository;
        _categoryRepository = categoryRepository;
        _navigation = navigation;
        InnerGeneratorViewModel = generatorViewModel;
    }

    protected void LoadCategories()
    {
        var data = _categoryRepository.GetAll();
        Categories.Clear();
        foreach (var c in data) Categories.Add(c);
        CategoryText = Categories.First(c => c.Id == 1).Name;
    }

    protected int CheckCategory(string catText)
    {
        if (string.IsNullOrWhiteSpace(catText)) return 1;
        
        var existingCategory = Categories.FirstOrDefault(c => 
            c.Name.Equals(catText.Trim(), StringComparison.OrdinalIgnoreCase));

        if (existingCategory != null)
        {
            return existingCategory.Id;
        }

        var newCategory = new Category { Name = catText.Trim() };
        return _categoryRepository.Add(newCategory);
    }

    [RelayCommand]
    private void ShowGenerator()
    {
        IsGeneratorVisible = !IsGeneratorVisible;
    }
}