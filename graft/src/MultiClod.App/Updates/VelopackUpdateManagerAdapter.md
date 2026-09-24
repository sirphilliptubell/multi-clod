# src/MultiClod.App/Updates/VelopackUpdateManagerAdapter.cs

- VelopackUpdateManagerAdapter · class · L11-L34 — internal sealed class VelopackUpdateManagerAdapter : IUpdateManager
- VelopackUpdateManagerAdapter · method · L14-L19 — public VelopackUpdateManagerAdapter(string repoUrl)
- CheckForUpdatesAsync · method · L21-L21 — public Task<UpdateInfo?> CheckForUpdatesAsync() => this.inner.CheckForUpdatesAsync();
- DownloadUpdatesAsync · method · L23-L23 — public Task DownloadUpdatesAsync(UpdateInfo updateInfo) => this.inner.DownloadUpdatesAsync(updateInfo);
- ApplyUpdatesAndRestart · method · L25-L26 — public void ApplyUpdatesAndRestart(VelopackAsset? toApply = null, string[]? restartArgs = null) =>
- UpdatePendingRestart · variable · L28-L28 — public VelopackAsset? UpdatePendingRestart => this.inner.UpdatePendingRestart;
- CurrentVersion · variable · L30-L30 — public SemanticVersion? CurrentVersion => this.inner.CurrentVersion;
- WaitExitThenApplyUpdates · method · L32-L33 — public void WaitExitThenApplyUpdates(VelopackAsset? toApply, bool silent, bool restart, string[]? restartArgs = null) =>
