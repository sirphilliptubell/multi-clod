# src/MultiClod.App/SessionLog/SubagentTranscriptWatcher.cs

- SubagentTranscriptWatcher · class · L18-L153 — public sealed class SubagentTranscriptWatcher : IDisposable
- SubagentTranscriptWatcher · method · L27-L38 — public SubagentTranscriptWatcher(string sessionDirectory)
- BeginWaiting · method · L44-L53 — private void BeginWaiting()
- OnDirectoryExists · method · L55-L95 — private void OnDirectoryExists()
- OnFileCreated · method · L97-L114 — private void OnFileCreated(string path)
- OnFileChanged · method · L116-L130 — private void OnFileChanged(string path)
- TryDescribe · method · L132-L142 — private static SessionLogSourceViewModel? TryDescribe(string path)
- Dispose · method · L144-L152 — public void Dispose()
