# src/MultiClod.App/Deeplink/DeeplinkImportStorage.cs

- DeeplinkImportStorage · class · L18-L50 — internal static class DeeplinkImportStorage
- Root · variable · L20-L20 — public static string Root { get; } = Path.Combine(MultiClodDataDirectory.Root, "deeplink-imports");
- GetImportDirectory · method · L25-L29 — public static string GetImportDirectory(string normalizedSourceKey)
- GetContentDirectory · method · L31-L31 — public static string GetContentDirectory(string importDirectory) => Path.Combine(importDirectory, "content");
- GetTempZipPath · method · L33-L33 — public static string GetTempZipPath(string importDirectory) => Path.Combine(importDirectory, "source.zip");
- GetCompleteMarkerPath · method · L35-L35 — public static string GetCompleteMarkerPath(string importDirectory) => Path.Combine(importDirectory, ".complete");
- SweepOnLaunch · method · L37-L49 — public static void SweepOnLaunch()
