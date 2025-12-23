namespace Interfaces;

public record EntryFilter
{ 
    public string? Email { get; init; }
    public int? CategoryId { get; set; }
            
    public string? Search { get; set; }
}   