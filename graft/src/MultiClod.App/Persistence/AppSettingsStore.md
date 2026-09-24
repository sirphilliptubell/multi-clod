# src/MultiClod.App/Persistence/AppSettingsStore.cs

- AppSettingsStore · class · L9-L24 — public sealed class AppSettingsStore
- AppSettingsStore · method · L13-L16 — public AppSettingsStore(string? dataDirectoryOverride = null)
- Load · method · L21-L21 — public AppSettings Load() => JsonFileStore<AppSettings>.TryLoad(this.filePath) ?? new AppSettings();
- Save · method · L23-L23 — public void Save(AppSettings settings) => JsonFileStore<AppSettings>.Save(this.filePath, settings);
