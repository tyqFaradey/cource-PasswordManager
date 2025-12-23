using System.ComponentModel.DataAnnotations;

namespace Models;

public class AppUser
{
    [Key] public int Id { get; set; }
    public byte[] Salt { get; set; }
    public string PasswordHash { get; set; }
    
    public DateTime SubscriptionExpiresAt { get; set; } = DateTime.MinValue;
}