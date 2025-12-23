using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Database;
using Interfaces;
using Services;
using Models;

namespace ViewModels;

public partial class RegisterViewModel(
    SecurityService securityService,
    MyDbContext dbContext,
    INavigationService navigation,
    SessionContext session)
    : ObservableObject, IPageViewModel
{
    public string Title => "Регистрация";
    
    [ObservableProperty] private string _password;
    [ObservableProperty] private string _confirmation;
    
    [RelayCommand]
    private void Register()
    {
        if (Password.Length == 0)
        {
            return;
        }
        
        if (Password != Confirmation)
        {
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