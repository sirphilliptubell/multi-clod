using System.IO;

namespace MultiClod.App.Persistence;

/// <summary>
/// Owns window-layout.json. Deliberately simpler than <see cref="SessionStore"/> (no debounce or
/// backup rotation) - this is only ever written once, from MainWindow.OnClosing, so there's no
/// rapid-mutation case to collapse and nothing irreplaceable to lose from a rare partial write.
/// </summary>
public sealed class WindowLayoutStore
{
    private readonly string filePath;

    public WindowLayoutStore(string? dataDirectoryOverride = null)
    {
        this.filePath = Path.Combine(dataDirectoryOverride ?? MultiClodDataDirectory.Root, "window-layout.json");
    }

    public WindowLayout? Load() => JsonFileStore<WindowLayout>.TryLoad(this.filePath);

    public void Save(WindowLayout layout) => JsonFileStore<WindowLayout>.Save(this.filePath, layout);
}
