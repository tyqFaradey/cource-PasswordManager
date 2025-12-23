using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Database;
using Interfaces;
using Services;

namespace ViewModels;

public partial class LoginViewModel : ObservableObject, IPageViewModel
{
    public string Title => "Вход";
    
    private readonly MyDbContext _dbContext;
    private readonly SecurityService _securityService;
    private readonly SessionContext _session;
    private readonly INavigationService _navigation;
    
    [ObservableProperty] private string _password;

    public LoginViewModel(MyDbContext dbContext, SecurityService securityService, 
                          SessionContext session, INavigationService navigation)
    {
        _dbContext = dbContext;
        _securityService = securityService;
        _session = session;
        _navigation = navigation;

        _session.Clear();
    }
    
    [RelayCommand]
    private void Login()
    {
        if (Password.Length == 0) return;
        var user = _dbContext.AppUser.FirstOrDefault();
        if (user == null) return;
        
        var calculatedHash = _securityService.HashPassword(Password, user.Salt);
        if (calculatedHash == user.PasswordHash)
        {
            _session.CurrentKey = _securityService.GenerateKey(Password, user.Salt);
            Password = string.Empty;
            
            if (user.SubscriptionExpiresAt > DateTime.Now) _navigation.NavigateTo<HomeViewModel>();
            else _navigation.NavigateTo<SubscriptionViewModel>();
        }
        else
        {
            Password = string.Empty;
        }
    }
}