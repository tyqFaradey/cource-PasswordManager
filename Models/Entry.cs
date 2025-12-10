using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models;

public class Entry
{
    [Key] public int Id { get; set; }

    [Required] public string Name { get; set; }

    public string Username { get; set; }

    public string Password { get; set; }

    public string Email { get; set; }

    public string URL { get; set; }
    
    public DateOnly ModifyingDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public DateOnly AddingDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    
    public int? CategoryId { get; set; }

    [ForeignKey(nameof(CategoryId))]
    public virtual Category Category { get; set; }
}