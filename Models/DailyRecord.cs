namespace MorningSavers.Models;

public sealed class DailyRecord
{
    public DateOnly Date { get; set; }
    public Dictionary<string, HabitCompletion> Habits { get; set; } = new();
    public string? JournalNote { get; set; }

    public int CompletedCount => Habits.Values.Count(h => h.Completed);
    public int TotalCount => Enum.GetNames(typeof(SaverHabit)).Length;
    public int Percentage => TotalCount == 0 ? 0 : (int)Math.Round((CompletedCount / (double)TotalCount) * 100);
    public bool IsCompleted => CompletedCount == TotalCount;

    public static DailyRecord Create(DateOnly date)
    {
        return new DailyRecord
        {
            Date = date,
            Habits = Enum.GetNames(typeof(SaverHabit))
                .ToDictionary(name => name, _ => new HabitCompletion())
        };
    }

    public void EnsureHabits()
    {
        foreach (var habit in Enum.GetNames(typeof(SaverHabit)))
        {
            Habits.TryAdd(habit, new HabitCompletion());
        }
    }
}
