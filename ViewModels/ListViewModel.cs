using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Interfaces;
using Services.Messages;


namespace ViewModels;

public partial class ListViewModel : ObservableObject, IRecipient<ApplyFilterMessage>
{
    private readonly IEntryRepository _repository;
    public FilterViewModel InnerFilterViewModel { get; }
    public ObservableCollection<ItemViewModel> EntriesList { get; } = [];
    public ListViewModel(IEntryRepository repository, FilterViewModel filterViewModel)
    {
        _repository = repository;
        InnerFilterViewModel = filterViewModel;
        
        WeakReferenceMessenger.Default.RegisterAll(this); 
        
        LoadEntries(new EntryFilter());
    }
    
    private void LoadEntries(EntryFilter filter)
    {
        var data = _repository.GetAll(filter);
        EntriesList.Clear();
        foreach (var item in data) EntriesList.Add(new ItemViewModel(item));
    }
    
    public void Receive(ApplyFilterMessage message)
    {
        LoadEntries(message.Value);
    }
}   