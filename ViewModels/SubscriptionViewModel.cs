using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Database;
using Interfaces;
using MaterialDesignThemes.Wpf;
using Services;
using Utilities;

namespace ViewModels;

public partial class SubscriptionViewModel(INavigationService navigation, MyDbContext context) : ObservableObject
{
    [ObservableProperty] 
    [NotifyPropertyChangedFor(nameof(PriceText))]
    private bool _isYearly = false; 

    public string PriceText => IsYearly ? "К оплате: 1000 ₽ / год" : "К оплате: 100 ₽ / месяц";

    
    [ObservableProperty] private string _cardNumber;
    [ObservableProperty] private string _expiryDate;
    [ObservableProperty] private string _cvc;
    [ObservableProperty] private string _holderName;
    
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _showErrorMessage = false;
    
    private CardCheckResult _validation = new();
    
    [RelayCommand]
    private void Pay()
    {
        _validation = CardValidator.Validate(CardNumber, ExpiryDate, Cvc, HolderName);
        ErrorMessage = string.Empty;
        
        if (!_validation.IsNumberValid) ErrorMessage += "Номер карты должен быть длинной 13-19 цифр"+"\n";
        if (!_validation.IsExpiryValid) ErrorMessage += "Не верная дата"+"\n";
        if (!_validation.IsCvcValid) ErrorMessage += "не верный CVC"+"\n";
        if (!_validation.IsHolderValid) ErrorMessage += "Не верное имя держателя карты";

        ShowErrorMessage = !_validation.IsValid;
        if (!_validation.IsValid) return;

        var user = context.AppUser.FirstOrDefault();
        if (user != null)
        {
            var startDate = user.SubscriptionExpiresAt > DateTime.Now 
                ? user.SubscriptionExpiresAt 
                : DateTime.Now;
            
            user.SubscriptionExpiresAt = IsYearly 
                ? startDate.AddYears(1) 
                : startDate.AddMonths(1);
            
            user.IsYearly = IsYearly;

            context.SaveChanges();
        } 
        navigation.NavigateTo<HomeViewModel>();
    }
    
    [RelayCommand]
    private void Logout()
    {
        context.AppUser.Remove(context.AppUser.FirstOrDefault());
    }
}