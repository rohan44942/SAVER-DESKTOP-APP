namespace MorningSavers.Models;

public sealed class AppSettings
{
    public bool StartupPromptAnswered { get; set; }
    public bool StartWithWindows { get; set; }
    public bool DarkMode { get; set; } = true;
    public DateOnly? RemindersDisabledDate { get; set; }
    public int ReminderFrequencyMinutes { get; set; } = 30;
}
