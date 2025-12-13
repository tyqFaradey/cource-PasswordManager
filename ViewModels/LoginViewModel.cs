using System.Windows.Controls;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Database;
using Helpers;
using Interfaces;
using Services;
using ViewModels;
using Helpers;

public partial class LoginViewModel : ObservableObject
{
    private readonly MyDbContext _dbContext;
    private readonly SecurityService _securityService;
    private readonly SessionContext _session;
    private readonly INavigationService _navigation;

    public LoginViewModel(MyDbContext dbContext, SecurityService securityService, 
                          SessionContext session, INavigationService navigation)
    {
        _dbContext = dbContext;
        _securityService = securityService;
        _session = session;
        _navigation = navigation;

        _session.CurrentKey = null;
    }

    [RelayCommand]
    private async Task Login(object parameter)
    {
        var passwordBox = parameter as PasswordBox;
        if (passwordBox == null) return;
        
        if (passwordBox.SecurePassword.Length == 0)
        {
            return;
        }
        
        var user = await _dbContext.AppUser.FirstOrDefaultAsync();

        if (user == null)
        {
            _navigation.NavigateTo<RegisterViewModel>();
            return;
        }
        
        string? tempPassword = SecureStringHelper.ConvertToUnsecureString(passwordBox.SecurePassword);
        
        try
        {
            string calculatedHash = _securityService.HashPassword(tempPassword, user.Salt);
            if (calculatedHash == user.PasswordHash)
            {
                _session.CurrentKey = _securityService.GenerateKey(tempPassword, user.Salt);
                passwordBox.Clear();
                _navigation.NavigateTo<HomeViewModel>();
            }
            else
            {
                passwordBox.Password = string.Empty;
                passwordBox.Focus();
            }
        }
        finally
        {
            tempPassword = null;
        }
    }
}