# src/MultiClod.App/Persistence/WindowLayoutStore.cs

- WindowLayoutStore · class · L10-L22 — public sealed class WindowLayoutStore
- WindowLayoutStore · method · L14-L17 — public WindowLayoutStore(string? dataDirectoryOverride = null)
- Load · method · L19-L19 — public WindowLayout? Load() => JsonFileStore<WindowLayout>.TryLoad(this.filePath);
- Save · method · L21-L21 — public void Save(WindowLayout layout) => JsonFileStore<WindowLayout>.Save(this.filePath, layout);
