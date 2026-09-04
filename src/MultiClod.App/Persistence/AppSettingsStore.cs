using System.IO;

namespace MultiClod.App.Persistence;

/// <summary>
/// Owns settings.json. Mirrors <see cref="WindowLayoutStore"/> - no debounce or backup rotation,
/// since settings only change on an explicit user action in SettingsView, not from rapid mutation.
/// </summary>
public sealed class AppSettingsStore
{
    private readonly string filePath;

    public AppSettingsStore(string? dataDirectoryOverride = null)
    {
        this.filePath = Path.Combine(dataDirectoryOverride ?? MultiClodDataDirectory.Root, "settings.json");
    }

    /// <summary>
    /// Never returns null - a missing or corrupt file just means "defaults", same as a first run.
    /// </summary>
    public AppSettings Load() => JsonFileStore<AppSettings>.TryLoad(this.filePath) ?? new AppSettings();

    public void Save(AppSettings settings) => JsonFileStore<AppSettings>.Save(this.filePath, settings);
}
