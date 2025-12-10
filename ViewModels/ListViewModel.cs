using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Interfaces;


namespace ViewModels;

public partial class ListViewModel : ObservableObject
{
    private readonly IEntryRepository _repository;
    public ObservableCollection<ItemViewModel> EntriesList { get; } = [];
    
    public ListViewModel(IEntryRepository repository)
    {
        _repository = repository;
        
        LoadEntries(new EntryFilter());
    }
    private void LoadEntries(EntryFilter filter)
    {
        var data = _repository.GetAll(filter);

        EntriesList.Clear();
        
        foreach (var item in data)
        {
            EntriesList.Add(new ItemViewModel(item));
        }
    }
}