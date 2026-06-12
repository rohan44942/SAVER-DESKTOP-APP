namespace MorningSavers.Models;

public sealed class JournalEntry
{
    public DateOnly Date { get; set; }
    public string Note { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}
