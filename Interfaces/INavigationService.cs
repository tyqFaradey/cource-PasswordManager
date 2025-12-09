using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel;

namespace Interfaces;

public interface INavigationService : INotifyPropertyChanged
{
    ObservableObject CurrentView { get; }
    void NavigateTo<T>() where T : ObservableObject;
    void NavigateTo<T>(object parameter) where T : ObservableObject, IInitializable;
}

public interface IInitializable
{
    void Init(object parameter);
}