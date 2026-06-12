namespace MorningSavers.Services;

public static class StartupLogger
{
    private static readonly object Lock = new();

    public static string LogFilePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "MorningSavers",
        "startup.log");

    public static void Log(string message)
    {
        try
        {
            var directory = Path.GetDirectoryName(LogFilePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
            lock (Lock)
            {
                File.AppendAllText(LogFilePath, line);
            }
        }
        catch
        {
            // Startup logging must never become the reason the application fails to open.
        }
    }

    public static void LogException(string context, Exception exception)
    {
        Log($"{context}: {exception}");
    }
}
