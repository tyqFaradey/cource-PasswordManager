using Services;

namespace Utilities;

public static class CardValidator
{
    public static CardCheckResult Validate(string number, string expiryDate, string cvc, string holderName)
    {
        return new CardCheckResult
        {
            IsNumberValid = IsCardNumberValid(number),
            IsExpiryValid = IsExpiryDateValid(expiryDate),
            IsCvcValid = IsCvcValid(cvc),
            IsHolderValid = IsHolderNameValid(holderName)
        };
    }
    
    private static bool IsCardNumberValid(string number)
    {
        if (string.IsNullOrWhiteSpace(number)) return false;
        
        string cleanNumber = new string(number.Where(char.IsDigit).ToArray());
        
        if (cleanNumber.Length < 13 || cleanNumber.Length > 19) return false;

        return true;
    }
    
    private static bool IsExpiryDateValid(string date)
    {
        if (string.IsNullOrWhiteSpace(date)) return false;
        
        var parts = date.Split('/', '.', ' ');
        if (parts.Length != 2) return false;

        if (!int.TryParse(parts[0], out int month) || !int.TryParse(parts[1], out int year))
            return false;

        if (month < 1 || month > 12) return false;
        
        int fullYear = 2000 + year;
        
        var daysInMonth = DateTime.DaysInMonth(fullYear, month);
        var expiryDate = new DateTime(fullYear, month, daysInMonth, 23, 59, 59);

        return expiryDate > DateTime.Now;
    }
    
    private static bool IsCvcValid(string cvc)
    {
        if (string.IsNullOrWhiteSpace(cvc)) return false;
        return cvc.Length == 3 && cvc.All(char.IsDigit);
    }
    
    private static bool IsHolderNameValid(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        return name.Trim().Length > 2; 
    }
}