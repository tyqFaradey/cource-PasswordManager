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
    private readonly ICategoryRepository _categoryRepository;
    private readonly IEntryRepository _entryRepository;
    
    private EntryFilter _filter = new EntryFilter();
    
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private Category? _selectedCategory;
    [ObservableProperty] private string? _selectedEmail = null;
    [ObservableProperty] private DateOnly? _selectedDate = null;
    
    public ObservableCollection<Category> Categories { get; } = [];
    public ObservableCollection<string> Emails { get; } = [];

    public FilterViewModel(ICategoryRepository repository, IEntryRepository entryRepository)
    {
        _categoryRepository = repository;
        _entryRepository = entryRepository;
        LoadCategories();
        LoadEmails();
    }

    [RelayCommand]
    private void SetFilters()
    {
        SearchText = string.Empty;
        SelectedCategory = null;
        SelectedEmail = null;
        SelectedDate = null;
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
    
    partial void OnSelectedEmailChanged(string? value)
    {
        _filter = _filter with { Email = value };
        ApplyFilter();
    }
    
    partial void OnSelectedDateChanged(DateOnly? value)
    {
        _filter = _filter with { AddingDate = value };
        ApplyFilter();
    }
    
    private void ApplyFilter()
    {
        WeakReferenceMessenger.Default.Send(new ApplyFilterMessage(_filter));
    }
    
    private void LoadCategories()
    {
        var data = _categoryRepository.GetAll();
        Categories.Clear();
        foreach (var c in data) Categories.Add(c);
    }
    
    private void LoadEmails()
    {
        var data = _entryRepository.GetEmails();
        Emails.Clear();
        foreach (var c in data) Emails.Add(c);
    }
}