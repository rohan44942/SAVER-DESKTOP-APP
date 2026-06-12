namespace MorningSavers.Services;

public static class AppPaths
{
    public static string Root { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "MorningSavers");

    public static string SettingsFile => Path.Combine(Root, "settings.json");
    public static string HistoryFile => Path.Combine(Root, "history.json");
    public static string JournalFile => Path.Combine(Root, "journal.json");

    public static void EnsureCreated() => Directory.CreateDirectory(Root);
}
