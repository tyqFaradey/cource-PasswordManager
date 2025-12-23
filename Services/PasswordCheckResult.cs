namespace Services;

public class PasswordCheckResult
{
    public bool HasMinLength { get; set; }
    public bool HasUpperCase { get; set; }
    public bool HasLowerCase { get; set; }
    public bool HasDigit { get; set; }
    public bool HasSymbol { get; set; }
    
    // Общий итог: валиден, только если все пункты true
    public bool IsValid => HasMinLength && HasUpperCase && HasLowerCase && HasDigit && HasSymbol;
}