namespace Interfaces;

public abstract record EntryFilter
{ 
    public string? Email { get; init; }
    public int? CategoryId { get; set; }
    public DateOnly? AddingDate { get; init; }
            
    public string? Search { get; set; }
}   