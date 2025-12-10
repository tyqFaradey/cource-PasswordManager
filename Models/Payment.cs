using System.ComponentModel.DataAnnotations;

namespace Models;

public class Payment
{
    [Key] public int Id { get; set; }
    
    [Required] public TariffType Tariff { get; set; }
    
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    
    [Required] public PaymentStatus Status { get; set; }
}

public enum TariffType
{
    Monthly, // 0
    Annual,  // 1
    Lifetime // 2
}

public enum PaymentStatus
{
    Pending,   // Ожидание
    Completed, // Успешно
    Failed,    // Ошибка
    Refunded   // Возврат
}