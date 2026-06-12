namespace MorningSavers.Models;

public sealed class StatsSummary
{
    public int TotalDaysTracked { get; init; }
    public int TotalCompletedDays { get; init; }
    public int CompletionRate { get; init; }
    public int CurrentStreak { get; init; }
    public int LongestStreak { get; init; }
}
