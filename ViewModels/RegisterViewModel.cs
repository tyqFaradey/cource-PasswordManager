using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Database;
using Interfaces;
using Services;
using Helpers;
using Models;

namespace ViewModels;

public partial class RegisterViewModel : ObservableObject
{
    
    private readonly SecurityService _securityService;
    private readonly MyDbContext _dbContext;
    private readonly INavigationService _navigation;
    private readonly SessionContext _session;

    public RegisterViewModel(SecurityService securityService, MyDbContext dbContext, INavigationService navigation, SessionContext session)
    {
        _securityService = securityService;
        _dbContext = dbContext;
        _navigation = navigation;
        _session = session;
        
        if (_dbContext.AppUser.Any()) _navigation.NavigateTo<LoginViewModel>();
    }
    
    [RelayCommand]
    private void Register(object parameter)
    {
        var boxes = parameter as object[];
        if (boxes == null || boxes.Length < 2) return;

        var pBoxMain = boxes[0] as PasswordBox;
        var pBoxConfirm = boxes[1] as PasswordBox;

        if (pBoxMain == null || pBoxConfirm == null) return;
        
        if (pBoxMain.SecurePassword.Length == 0)
        {
            MessageBox.Show("Пароль не может быть пустым");
            return;
        }
        
        if (!SecureStringHelper.AreEqual(pBoxMain.SecurePassword, pBoxConfirm.SecurePassword))
        {
            MessageBox.Show("Пароли не совпадают!");
            pBoxConfirm.Clear();
            return;
        }
        
        CreateAccountSafe(pBoxMain.SecurePassword);
        
        pBoxMain.Clear();
        pBoxConfirm.Clear();

        _navigation.NavigateTo<HomeViewModel>();
    }
    
    private void CreateAccountSafe(System.Security.SecureString securePassword)
    {
        var tempPassword = SecureStringHelper.ConvertToUnsecureString(securePassword);

        try
        {
            var salt = _securityService.GenerateSalt();
            var hash = _securityService.HashPassword(tempPassword, salt);
            
            var user = new AppUser
            {
                Salt = salt,
                PasswordHash = hash
            };
            
            _dbContext.AppUser.Add(user);
            _dbContext.SaveChanges();

            _session.CurrentKey = _securityService.GenerateKey(tempPassword, salt);
        }
        finally
        {
            tempPassword = null; 
        }
    }
    
}