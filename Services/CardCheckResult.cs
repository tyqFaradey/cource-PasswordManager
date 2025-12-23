namespace Services;

public class CardCheckResult
{
    public bool IsNumberValid { get; set; }
    public bool IsExpiryValid { get; set; }
    public bool IsCvcValid { get; set; }
    public bool IsHolderValid { get; set; }

    // Общий итог: карта валидна, только если все поля верны
    public bool IsValid => IsNumberValid && IsExpiryValid && IsCvcValid && IsHolderValid;
}