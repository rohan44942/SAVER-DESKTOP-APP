using System.Text.Json;
using System.Text.Json.Serialization;

namespace MorningSavers.Services;

public static class JsonFileStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public static T Load<T>(string path, T fallback)
    {
        if (!File.Exists(path))
        {
            StartupLogger.Log($"JSON file missing, creating default: {path}");
            Save(path, fallback);
            return fallback;
        }

        try
        {
            StartupLogger.Log($"Loading JSON file: {path}");
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, Options) ?? fallback;
        }
        catch (JsonException exception)
        {
            StartupLogger.LogException($"Corrupt JSON detected: {path}", exception);
            QuarantineCorruptFile(path);
            Save(path, fallback);
            return fallback;
        }
        catch (NotSupportedException exception)
        {
            StartupLogger.LogException($"Unsupported JSON content detected: {path}", exception);
            QuarantineCorruptFile(path);
            Save(path, fallback);
            return fallback;
        }
    }

    public static void Save<T>(string path, T value)
    {
        AppPaths.EnsureCreated();
        var json = JsonSerializer.Serialize(value, Options);
        File.WriteAllText(path, json);
        StartupLogger.Log($"Saved JSON file: {path}");
    }

    private static void QuarantineCorruptFile(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                return;
            }

            var corruptPath = $"{path}.corrupt";
            if (File.Exists(corruptPath))
            {
                corruptPath = $"{path}.{DateTime.Now:yyyyMMddHHmmss}.corrupt";
            }

            File.Move(path, corruptPath);
            StartupLogger.Log($"Renamed corrupt JSON file to: {corruptPath}");
        }
        catch (Exception exception)
        {
            StartupLogger.LogException($"Failed to rename corrupt JSON file: {path}", exception);
        }
    }
}
