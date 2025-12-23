using Services;

namespace Utilities;

public class PasswordValidator
{
    private const int DefaultMinLength = 8;
    
    public static PasswordCheckResult Validate(string password, int minLength = DefaultMinLength)
    {
        if (string.IsNullOrEmpty(password))
        {
            return new PasswordCheckResult();
        }

        return new PasswordCheckResult
        {
            HasMinLength = password.Length >= minLength,
            HasLowerCase = password.Any(char.IsLower),
            HasUpperCase = password.Any(char.IsUpper),
            HasDigit = password.Any(char.IsDigit),
            HasSymbol = password.Any(c => !char.IsLetterOrDigit(c))
        };
    }

}