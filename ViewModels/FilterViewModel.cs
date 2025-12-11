using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Input;

using Interfaces;
using Models;
using Services.Messages;

namespace ViewModels;

public partial class FilterViewModel : ObservableObject
{
    private readonly ICategoryRepository _repository;
    private EntryFilter _filter = new EntryFilter();
    
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private Category? _selectedCategory;
    [ObservableProperty] private string _selectedEmail;
    
    public ObservableCollection<Category> Categories { get; } = [];
    public ObservableCollection<string> Emails { get; } = [];

    public FilterViewModel(ICategoryRepository repository)
    {
        _repository = repository;
        LoadCategories();
        LoadEmails();
    }
    
    partial void OnSearchTextChanged(string value)
    {
        _filter = _filter with { Search = value };
        ApplyFilter();
    }
    
    partial void OnSelectedCategoryChanged(Category? value)
    {
        _filter = _filter with { CategoryId = value?.Id };
        ApplyFilter();
    }
    
    partial void OnSelectedEmailChanged(string value)
    {
        _filter = _filter with { Email = value };
        ApplyFilter();
    }
    
    private void ApplyFilter()
    {
        WeakReferenceMessenger.Default.Send(new ApplyFilterMessage(_filter));
    }
    
    private void LoadCategories()
    {
        var data = _repository.GetAll();
        Categories.Clear();
        foreach (var c in data) Categories.Add(c);
    }
    
    private void LoadEmails()
    {
        
    }
}