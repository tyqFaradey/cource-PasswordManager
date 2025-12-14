using System.Text;

namespace Utilities;

public static class PasswordGenerator
{
    private const string LowerCase = "abcdefghijklmnopqrstuvwxyz";
    private const string UpperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Numbers = "0123456789";
    private const string Specials = "!@#$%^&*()_-+=[{]};:<>|./?";
    
    private static readonly Random _random = new Random();
    
    public static string Generate(int length=6, bool useLower=true, bool useUpper=true, bool useNumbers=false, bool useSpecial=false)
    {
        var charPool = new StringBuilder();
        
        if (useLower) charPool.Append(LowerCase);
        if (useUpper) charPool.Append(UpperCase);
        if (useNumbers) charPool.Append(Numbers);
        if (useSpecial) charPool.Append(Specials);

        var password = new StringBuilder();
        string availableChars = charPool.ToString();

        // Генерация пароля
        for (int i = 0; i < length; i++)
        {
            int index = _random.Next(availableChars.Length);
            password.Append(availableChars[index]);
        }

        return password.ToString();
    }
}