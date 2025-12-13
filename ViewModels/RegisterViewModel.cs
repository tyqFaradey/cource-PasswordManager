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

public partial class RegisterViewModel(
    SecurityService securityService,
    MyDbContext dbContext,
    INavigationService navigation,
    SessionContext session)
    : ObservableObject
{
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

        navigation.NavigateTo<HomeViewModel>();
    }
    
    private void CreateAccountSafe(System.Security.SecureString securePassword)
    {
        var tempPassword = SecureStringHelper.ConvertToUnsecureString(securePassword);

        try
        {
            var salt = securityService.GenerateSalt();
            var hash = securityService.HashPassword(tempPassword, salt);
            
            var user = new AppUser
            {
                Salt = salt,
                PasswordHash = hash
            };
            
            dbContext.AppUser.Add(user);
            dbContext.SaveChanges();

            session.CurrentKey = securityService.GenerateKey(tempPassword, salt);
        }
        finally
        {
            tempPassword = null; 
        }
    }
    
}