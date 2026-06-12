using MorningSavers.Models;

namespace MorningSavers.Services;

public sealed class DataService
{
    private static readonly string[] Quotes =
    [
        "Win the morning, win the day.",
        "Small steps before sunrise become big changes after sunset.",
        "Your first victory today can be quiet.",
        "Start with intention. Finish with momentum.",
        "A better day begins with one checked box.",
        "Discipline is self-respect in motion.",
        "Give the morning a shape before the world does."
    ];

    public AppSettings Settings { get; private set; } = new();
    public List<DailyRecord> History { get; private set; } = [];
    public List<JournalEntry> Journal { get; private set; } = [];
    public DailyRecord Today { get; private set; } = DailyRecord.Create(DateOnly.FromDateTime(DateTime.Today));

    public void Initialize()
    {
        StartupLogger.Log("DataService.Initialize started");
        AppPaths.EnsureCreated();
        StartupLogger.Log($"App data directory ready: {AppPaths.Root}");

        Settings = JsonFileStore.Load(AppPaths.SettingsFile, new AppSettings());
        History = JsonFileStore.Load(AppPaths.HistoryFile, new List<DailyRecord>());
        Journal = JsonFileStore.Load(AppPaths.JournalFile, new List<JournalEntry>());
        StartupLogger.Log($"JSON loaded. History records: {History.Count}; Journal entries: {Journal.Count}");

        foreach (var record in History)
        {
            record.EnsureHabits();
        }

        EnsureToday();
        SaveAll();
        StartupLogger.Log("DataService.Initialize completed");
    }

    public DailyRecord EnsureToday()
    {
        StartupLogger.Log("DataService.EnsureToday started");
        var today = DateOnly.FromDateTime(DateTime.Today);
        Today = History.FirstOrDefault(r => r.Date == today) ?? DailyRecord.Create(today);
        Today.EnsureHabits();

        if (!History.Any(r => r.Date == today))
        {
            History.Add(Today);
            StartupLogger.Log($"Created daily record for {today:yyyy-MM-dd}");
        }

        History = History.OrderByDescending(r => r.Date).ToList();
        Today = History.First(r => r.Date == today);
        StartupLogger.Log($"DataService.EnsureToday completed. Completed today: {Today.CompletedCount}/{Today.TotalCount}");
        return Today;
    }

    public void SetHabit(string habit, bool completed)
    {
        EnsureToday();
        if (!Today.Habits.TryGetValue(habit, out var completion))
        {
            completion = new HabitCompletion();
            Today.Habits[habit] = completion;
        }

        completion.Completed = completed;
        completion.CompletedAt = completed ? DateTime.Now : null;
        SaveHistory();
    }

    public void SaveJournal(string note)
    {
        EnsureToday();
        Today.JournalNote = note;

        var entry = Journal.FirstOrDefault(j => j.Date == Today.Date);
        if (entry is null)
        {
            Journal.Add(new JournalEntry { Date = Today.Date, Note = note, UpdatedAt = DateTime.Now });
        }
        else
        {
            entry.Note = note;
            entry.UpdatedAt = DateTime.Now;
        }

        SaveHistory();
        SaveJournal();
    }

    public string GetJournalNote(DateOnly date)
    {
        return Journal.FirstOrDefault(j => j.Date == date)?.Note
            ?? History.FirstOrDefault(h => h.Date == date)?.JournalNote
            ?? string.Empty;
    }

    public StatsSummary GetStats()
    {
        var ordered = History.OrderBy(h => h.Date).ToList();
        var total = ordered.Count;
        var completed = ordered.Count(h => h.IsCompleted);
        return new StatsSummary
        {
            TotalDaysTracked = total,
            TotalCompletedDays = completed,
            CompletionRate = total == 0 ? 0 : (int)Math.Round(completed / (double)total * 100),
            CurrentStreak = CalculateCurrentStreak(),
            LongestStreak = CalculateLongestStreak()
        };
    }

    public int RemainingToday() => Today.TotalCount - Today.CompletedCount;

    public string RandomQuote()
    {
        var seed = DateOnly.FromDateTime(DateTime.Today).DayNumber;
        return Quotes[new Random(seed).Next(Quotes.Length)];
    }

    public void SaveSettings() => JsonFileStore.Save(AppPaths.SettingsFile, Settings);
    public void SaveHistory() => JsonFileStore.Save(AppPaths.HistoryFile, History.OrderByDescending(h => h.Date).ToList());
    public void SaveJournal() => JsonFileStore.Save(AppPaths.JournalFile, Journal.OrderByDescending(j => j.Date).ToList());
    public void SaveAll()
    {
        SaveSettings();
        SaveHistory();
        SaveJournal();
    }

    private int CalculateCurrentStreak()
    {
        EnsureToday();
        var date = DateOnly.FromDateTime(DateTime.Today);
        var streak = 0;

        while (true)
        {
            var record = History.FirstOrDefault(h => h.Date == date);
            if (record is null || !record.IsCompleted)
            {
                break;
            }

            streak++;
            date = date.AddDays(-1);
        }

        return streak;
    }

    private int CalculateLongestStreak()
    {
        var longest = 0;
        var current = 0;

        foreach (var record in History.OrderBy(h => h.Date))
        {
            if (record.IsCompleted)
            {
                current++;
                longest = Math.Max(longest, current);
            }
            else
            {
                current = 0;
            }
        }

        return longest;
    }
}
