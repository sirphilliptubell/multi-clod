# src/MultiClod.App/Costs/SessionCostCacheFile.cs

- SessionCostCacheFile · class · L12-L34 — internal sealed class SessionCostCacheFile
- LastReadOffset · variable · L14-L14 — public long LastReadOffset { get; set; }
- SourceLastWriteUtc · variable · L18-L18 — public DateTime SourceLastWriteUtc { get; set; }
- ModelCostsUsd · variable · L20-L20 — public Dictionary<string, decimal?> ModelCostsUsd { get; set; } = new();
- SidecarPathFor · method · L24-L27 — public static string SidecarPathFor(string jsonlPath) =>
- TryLoad · method · L29-L30 — public static SessionCostCacheFile? TryLoad(string sidecarPath) =>
- Save · method · L32-L33 — public static void Save(string sidecarPath, SessionCostCacheFile data) =>
