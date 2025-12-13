namespace Services;

public class SessionContext
{
    public byte[]? CurrentKey { get; set; }
    public byte[]? UserSalt { get; set; } 
    public bool IsLoggedIn => CurrentKey != null;
    public void Clear()
    {
        CurrentKey = null;
    }
}