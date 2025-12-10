using CommunityToolkit.Mvvm.ComponentModel;
using Interfaces;

namespace ViewModels;

public partial class HomeViewModel(INavigationService navigation, ListViewModel listViewModel)
    : ObservableObject
{
    public ListViewModel InternalListViewModel { get; } = listViewModel;
}