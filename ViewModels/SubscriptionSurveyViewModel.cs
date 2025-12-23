using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Database;
using Interfaces;
using Models;

namespace ViewModels;

public partial class SubscriptionSurveyViewModel : ObservableObject
{
    private readonly MyDbContext _dbContext;
    private readonly INavigationService _navigationService;
    
    [ObservableProperty] private string _type;
    [ObservableProperty] private int _price;
    [ObservableProperty] private string _daysLeft;

    public SubscriptionSurveyViewModel(MyDbContext context, INavigationService navigationService)
    {
        _dbContext = context;
        _navigationService = navigationService;
        
        var user = _dbContext.AppUser.First();
        Type = (bool)user.IsYearly! ? "Годовая" : "Месячная";
        Price = (bool)user.IsYearly! ? 1000 : 100;

        var diff = user.SubscriptionExpiresAt - DateTime.Now;

        DaysLeft = $"{diff.Days} {StringHelper.GetDeclension(diff.Days,"день","дня","дней")}, " +
                   $"{diff.Hours} {StringHelper.GetDeclension(diff.Hours,"час","часа","часов")}";
    }
    
    [RelayCommand]
    private void Back() => _navigationService.NavigateTo<HomeViewModel>();
}

public static class StringHelper
{
    public static string GetDeclension(int number, string nominative, string genitive, string plural)
    {
        number = Math.Abs(number) % 100;
        var n1 = number % 10;

        if (number > 10 && number < 20) 
            return plural;
        
        if (n1 > 1 && n1 < 5) 
            return genitive;
        
        if (n1 == 1) 
            return nominative;
        
        return plural;
    }
}