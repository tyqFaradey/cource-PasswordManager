namespace Services;

public class EntryCheckResult
{
    public bool IsNameValid { get; set; }
    public bool IsUsernameValid { get; set; }
    public bool IsPasswordValid { get; set; }
    
    public bool IsValid => IsNameValid && IsUsernameValid && IsPasswordValid;
}