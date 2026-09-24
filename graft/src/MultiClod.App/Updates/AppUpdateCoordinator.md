# src/MultiClod.App/Updates/AppUpdateCoordinator.cs

- AppUpdateCoordinator · class · L11-L162 — public sealed class AppUpdateCoordinator
- Status · variable · L31-L31 — public AppUpdateStatus? Status => this.status;
- CurrentVersionText · variable · L40-L40 — public string? CurrentVersionText { get; }
- AppUpdateCoordinator · method · L42-L45 — public AppUpdateCoordinator(IUpdateManager? manager)
- TryGetCurrentVersionText · method · L47-L56 — private static string? TryGetCurrentVersionText(IUpdateManager? manager)
- CreateForRuntime · method · L58-L61 — public static AppUpdateCoordinator CreateForRuntime()
- RunStartupCheckAndApplyIfFound · method · L68-L84 — public bool RunStartupCheckAndApplyIfFound(string[] originalArgs)
- StartPeriodicChecks · method · L86-L96 — public void StartPeriodicChecks(Dispatcher dispatcher)
- CheckAndDownloadInBackgroundAsync · method · L98-L126 — private async Task CheckAndDownloadInBackgroundAsync()
- SetStatus · method · L133-L142 — private void SetStatus(AppUpdateStatus newStatus)
- ApplyPendingUpdateOnExit · method · L144-L148 — public void ApplyPendingUpdateOnExit()
- TryApplyPendingUpdateOnCrash · method · L154-L161 — public bool TryApplyPendingUpdateOnCrash()
