namespace MultiClod.App.SessionLog;

/// <summary>
/// Shared debounce/backstop defaults for watchers built on FileChangeWatcher, so
/// TranscriptFileTailer and SessionCostMonitorService tune their (independent) debounce/backstop
/// timers off one declaration instead of copy-pasted matching constants.
/// </summary>
internal static class FileWatchTuning
{
    public static readonly TimeSpan DefaultDebounceDelay = TimeSpan.FromMilliseconds(200);

    public static readonly TimeSpan DefaultBackstopInterval = TimeSpan.FromSeconds(2);
}
