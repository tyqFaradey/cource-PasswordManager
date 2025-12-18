using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;

using Models;
using Services.Messages;

namespace ViewModels;

public partial class ItemViewModel(Entry entry) : ObservableObject
{
    public string Name => entry.Name;
    public string Username => entry.Username;
    public string Email => entry.Email;

    [RelayCommand]
    private void CopyPassword()
    {
        Clipboard.SetText(entry.Password);
    }
    
    [RelayCommand]
    private void ToSurvey() => WeakReferenceMessenger.Default.Send(new SurveyEntryMessage(entry));
}