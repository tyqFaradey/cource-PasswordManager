using Services;

namespace Utilities;

public class EntryValidator
{
    public static EntryCheckResult Validate(string? name, string? username, string? password)
    {
        return new EntryCheckResult
        {
            IsNameValid = !string.IsNullOrWhiteSpace(name),
            IsUsernameValid = !string.IsNullOrWhiteSpace(username),
            IsPasswordValid = !string.IsNullOrWhiteSpace(password),
        };
    }
}