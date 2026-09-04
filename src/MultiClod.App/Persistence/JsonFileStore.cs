using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MultiClod.App.Persistence;

/// <summary>
/// Shared load/save primitive behind AppSettingsStore, WindowLayoutStore, SessionCostCacheFile and
/// SessionStore: one JsonSerializerOptions (enums stored as their member name, not a numeric
/// ordinal, so a file stays readable and a future enum reorder can't silently reinterpret an
/// already-saved value), a load that treats a missing or corrupt file as "nothing saved yet"
/// rather than throwing, and a write-to-.tmp-then-move save so a crash mid-write never leaves a
/// half-written (unparseable) file behind.
/// </summary>
internal static class JsonFileStore<T>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    /// <summary>
    /// Default on a missing file, corrupt JSON, or an I/O failure - callers decide what "nothing to
    /// load" means for their type (a fresh default instance, or null).
    /// </summary>
    public static T? TryLoad(string path)
    {
        if (!File.Exists(path))
        {
            return default;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonOptions);
        }
        catch (JsonException)
        {
            return default;
        }
        catch (IOException)
        {
            return default;
        }
    }

    public static void Save(string path, T value)
    {
        try
        {
            var directory = Path.GetDirectoryName(path);
            if (directory is { Length: > 0 })
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(value, JsonOptions);
            var tmpPath = path + ".tmp";
            File.WriteAllText(tmpPath, json);
            File.Move(tmpPath, path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Best-effort persistence: a locked file or full disk shouldn't crash the caller.
        }
    }
}
