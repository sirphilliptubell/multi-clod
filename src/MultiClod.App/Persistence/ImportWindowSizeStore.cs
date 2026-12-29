using System.IO;

namespace MultiClod.App.Persistence;

/// <summary>The Import Session window's last size, in device-independent pixels.</summary>
public sealed class ImportWindowSize
{
    public double Width { get; init; }

    public double Height { get; init; }
}

/// <summary>
/// Owns import-window-size.json, so ImportSessionWindow reopens at whatever size the user last
/// left it at. Same simple, no-backup shape as <see cref="WindowLayoutStore"/>.
/// </summary>
public sealed class ImportWindowSizeStore
{
    private readonly string filePath;

    public ImportWindowSizeStore(string? dataDirectoryOverride = null)
    {
        this.filePath = Path.Combine(dataDirectoryOverride ?? MultiClodDataDirectory.Root, "import-window-size.json");
    }

    public ImportWindowSize? Load() => JsonFileStore<ImportWindowSize>.TryLoad(this.filePath);

    public void Save(ImportWindowSize size) => JsonFileStore<ImportWindowSize>.Save(this.filePath, size);
}
