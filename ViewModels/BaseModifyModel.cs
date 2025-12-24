using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Interfaces;
using MaterialDesignThemes.Wpf;
using Models;
using Services;
using Services.Messages;
using Utilities;

namespace ViewModels;

public partial class BaseModifyModel : ObservableObject, IRecipient<ApplyPasswordMessage>
{
    public GeneratorViewModel InnerGeneratorViewModel { get; }
    [ObservableProperty] private bool _isGeneratorVisible = false;

    protected readonly IEntryRepository _entryRepository;
    protected readonly ICategoryRepository _categoryRepository;
    protected readonly INavigationService _navigation;
    
    [ObservableProperty] private Entry _newEntry = new Entry();
    [ObservableProperty] private string _categoryText = string.Empty;
    
    public ObservableCollection<Category> Categories { get; } = [];
    
    [ObservableProperty] private string _password = string.Empty;
    
    
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _showErrorMessage = false;
    
    protected EntryCheckResult _validation = new();

    protected BaseModifyModel(IEntryRepository entryRepository, ICategoryRepository categoryRepository,
        INavigationService navigation, GeneratorViewModel generatorViewModel)
    {
        _entryRepository = entryRepository;
        _categoryRepository = categoryRepository;
        _navigation = navigation;
        InnerGeneratorViewModel = generatorViewModel;
        WeakReferenceMessenger.Default.Register(this);
    }
    
    protected void ShowError(EntryCheckResult result)
    {
        ShowErrorMessage = true;
        ErrorMessage = "Запись обязательно должна содержать:\n";
        if (!result.IsNameValid) ErrorMessage += "Название\n";
        if (!result.IsUsernameValid) ErrorMessage += "Логин\n";
        if (!result.IsPasswordValid) ErrorMessage += "Пароль";
    }
    
    protected void LoadCategories()
    {
        var data = _categoryRepository.GetAll();
        Categories.Clear();
        foreach (var c in data) Categories.Add(c);
        CategoryText = Categories.First().Name;
    }

    protected int CheckCategory(string catText)
    {
        if (string.IsNullOrWhiteSpace(catText)) return Categories.First().Id;
        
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
    private void ShowGenerator() =>  IsGeneratorVisible = !IsGeneratorVisible;
    public void Receive(ApplyPasswordMessage message)
    {
        Password = message.Value;
        NewEntry.Password = Password;
    }
}