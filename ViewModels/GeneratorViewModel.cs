using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Interfaces;
using Services.Messages;
using Utilities;

namespace ViewModels;

public partial class GeneratorViewModel : ObservableObject, IPageViewModel
{
    public string Title => "";

    [ObservableProperty] private string _generatedPassword;
    [ObservableProperty] private int _passwordLength = 10;
    
    [ObservableProperty] private bool _useLowerCase = true;
    [ObservableProperty] private bool _useUpperCase = true;
    [ObservableProperty] private bool _useNumbers = true;
    [ObservableProperty] private bool _useSymbols = false;

    public GeneratorViewModel()
    {
        GeneratePassword();
    }

    [RelayCommand]
    private void ApplyPassword()
    {
        WeakReferenceMessenger.Default.Send(new ApplyPasswordMessage(GeneratedPassword));
    }
    
    [RelayCommand]
    private void GeneratePassword()
    {
        GeneratedPassword = PasswordGenerator.Generate(PasswordLength, UseLowerCase, UseUpperCase, UseNumbers, UseSymbols);
    }
}