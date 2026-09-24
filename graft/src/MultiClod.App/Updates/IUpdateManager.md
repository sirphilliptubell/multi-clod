# src/MultiClod.App/Updates/IUpdateManager.cs

- IUpdateManager · interface · L11-L23 — public interface IUpdateManager
- CheckForUpdatesAsync · method · L12-L12 — Task<UpdateInfo?> CheckForUpdatesAsync();
- DownloadUpdatesAsync · method · L14-L14 — Task DownloadUpdatesAsync(UpdateInfo updateInfo);
- ApplyUpdatesAndRestart · method · L16-L16 — void ApplyUpdatesAndRestart(VelopackAsset? toApply = null, string[]? restartArgs = null);
- UpdatePendingRestart · variable · L18-L18 — VelopackAsset? UpdatePendingRestart { get; }
- WaitExitThenApplyUpdates · method · L20-L20 — void WaitExitThenApplyUpdates(VelopackAsset? toApply, bool silent, bool restart, string[]? restartArgs = null);
- CurrentVersion · variable · L22-L22 — SemanticVersion? CurrentVersion { get; }
