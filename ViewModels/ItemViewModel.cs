using CommunityToolkit.Mvvm.ComponentModel;
using Models;

namespace ViewModels;

public partial class ItemViewModel(Entry entry) : ObservableObject
{
    public string Name => entry.Name;
    public string Username => entry.Username;
    public string Email => entry.Email;
}