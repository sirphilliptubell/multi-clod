# src/MultiClod.App/Costs/SessionCostCacheFile.cs

- SessionCostCacheFile · class · L12-L39 — internal sealed class SessionCostCacheFile
- LastReadOffset · variable · L14-L14 — public long LastReadOffset { get; set; }
- SourceLastWriteUtc · variable · L18-L18 — public DateTime SourceLastWriteUtc { get; set; }
- ModelCostsUsd · variable · L20-L20 — public Dictionary<string, decimal?> ModelCostsUsd { get; set; } = new();
- LastModelSlug · variable · L25-L25 — public string? LastModelSlug { get; set; }
- SidecarPathFor · method · L29-L32 — public static string SidecarPathFor(string jsonlPath) =>
- TryLoad · method · L34-L35 — public static SessionCostCacheFile? TryLoad(string sidecarPath) =>
- Save · method · L37-L38 — public static void Save(string sidecarPath, SessionCostCacheFile data) =>
