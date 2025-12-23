using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Database;
using Interfaces;
using Services;
using Models;
using Utilities;

namespace ViewModels;

public partial class RegisterViewModel(
    SecurityService securityService,
    MyDbContext dbContext,
    INavigationService navigation,
    SessionContext session)
    : ObservableObject
{
    [ObservableProperty] private string _password;
    [ObservableProperty] private string _confirmation;
    
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _showErrorMessage = false;
    
    private PasswordCheckResult _validationPassword = new();
    
    
    [RelayCommand]
    private void Register()
    {
        _validationPassword = PasswordValidator.Validate(Password);
        ErrorMessage = "Пароль должен содержать: \n";
        
        if (!_validationPassword.HasMinLength) ErrorMessage += "    минимум 8 символов"+"\n";
        if (!_validationPassword.HasLowerCase) ErrorMessage += "    Латинские строчные буквы (a-z)"+"\n";
        if (!_validationPassword.HasUpperCase) ErrorMessage += "    Латинские заглавные буквы (A-Z)"+"\n";
        if (!_validationPassword.HasDigit) ErrorMessage += "    цифры (0-9)"+"\n";
        if (!_validationPassword.HasSymbol) ErrorMessage += "   символы (!$*&)"+"\n";
        Console.WriteLine(ErrorMessage);
        ShowErrorMessage = !_validationPassword.IsValid;
        Console.WriteLine(ShowErrorMessage);
        if (!_validationPassword.IsValid) return;


        if (Password != Confirmation)
        {
            ShowErrorMessage = true;
            ErrorMessage = "Пароли не совпадают";
            return;
        }
        
        CreateAccount(Password);

        navigation.NavigateTo<SubscriptionViewModel>();
    }
    
    private void CreateAccount(string password)
    {
        var salt = securityService.GenerateSalt();
        var hash = securityService.HashPassword(password, salt);
            
        var user = new AppUser { Salt = salt, PasswordHash = hash, SubscriptionExpiresAt = DateTime.MinValue };
            
        dbContext.AppUser.Add(user);
        dbContext.SaveChanges();

        session.CurrentKey = securityService.GenerateKey(password, salt);
    }
    
}