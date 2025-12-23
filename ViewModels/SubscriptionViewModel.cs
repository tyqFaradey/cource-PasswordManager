using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Database;
using Interfaces;

namespace ViewModels;

public partial class SubscriptionViewModel(INavigationService navigation, MyDbContext context) : ObservableObject
{
    private readonly INavigationService _navigation = navigation;
    private readonly MyDbContext _context = context;
    
    [ObservableProperty] 
    [NotifyPropertyChangedFor(nameof(PriceText))]
    private bool _isYearly = false; 

    public string PriceText => IsYearly ? "К оплате: 1000 ₽ / год" : "К оплате: 100 ₽ / месяц";

    
    [ObservableProperty] private string _cardNumber;
    [ObservableProperty] private string _expiryDate;
    [ObservableProperty] private string _cvc;
    [ObservableProperty] private string _holderName;
    
    [RelayCommand]
    private void Pay()
    {
        if (string.IsNullOrWhiteSpace(CardNumber) || 
            string.IsNullOrWhiteSpace(ExpiryDate) || 
            string.IsNullOrWhiteSpace(Cvc))
        {
            return;
        }

        var user = _context.AppUser.FirstOrDefault();
        if (user != null)
        {
            var startDate = user.SubscriptionExpiresAt > DateTime.Now 
                ? user.SubscriptionExpiresAt 
                : DateTime.Now;
            
            user.SubscriptionExpiresAt = IsYearly 
                ? startDate.AddYears(1) 
                : startDate.AddMonths(1);
            
            user.IsYearly = IsYearly;

            _context.SaveChanges();
        }
        _navigation.NavigateTo<HomeViewModel>();
    }
    
    [RelayCommand]
    private void Logout()
    {
        _context.AppUser.Remove(_context.AppUser.FirstOrDefault());
    }
}