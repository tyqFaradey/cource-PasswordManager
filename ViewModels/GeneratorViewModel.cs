using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Interfaces;
using Services.Messages;
using Utilities;

namespace ViewModels;

public partial class GeneratorViewModel : ObservableObject
{
    [ObservableProperty] private string _generatedPassword;
    [ObservableProperty] private int _passwordLength = 12;
    private int _minLength = 6;
    private int _maxLength = 32;
    
    [ObservableProperty] private bool _useLowerCase = true;
    [ObservableProperty] private bool _useUpperCase = true;
    [ObservableProperty] private bool _useNumbers = true;
    [ObservableProperty] private bool _useSymbols = false;

    [RelayCommand]
    private void DecreaseLength()
    {
        if (PasswordLength > _minLength) PasswordLength--;
    }
    
    [RelayCommand]
    private void IncreaseLength()
    {
        if (PasswordLength < _maxLength) PasswordLength++;
    }

    [RelayCommand]
    private void GeneratePassword()
    {
        GeneratedPassword = PasswordGenerator.Generate(PasswordLength, UseLowerCase, UseUpperCase, UseNumbers, UseSymbols);
        WeakReferenceMessenger.Default.Send(new ApplyPasswordMessage(GeneratedPassword));
    }
    partial void OnPasswordLengthChanged(int value) => GeneratePassword();
    partial void OnUseUpperCaseChanged(bool value) => GeneratePassword();
    partial void OnUseNumbersChanged(bool value) => GeneratePassword();
    partial void OnUseSymbolsChanged(bool value) => GeneratePassword();
}