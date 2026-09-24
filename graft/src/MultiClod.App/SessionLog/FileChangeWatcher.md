# src/MultiClod.App/SessionLog/FileChangeWatcher.cs

- FileWatchState · enum · L5-L10 — public enum FileWatchState
- FileChangeWatcher · class · L21-L106 — public sealed class FileChangeWatcher : IDisposable
- FileChangeWatcher · method · L29-L39 — public FileChangeWatcher(string filePath)
- State · variable · L45-L45 — public FileWatchState State { get; private set; } = FileWatchState.WaitingForDirectory;
- BeginWaiting · method · L47-L58 — private void BeginWaiting()
- OnDirectoryExists · method · L60-L73 — private void OnDirectoryExists()
- OnFileExists · method · L75-L90 — private void OnFileExists()
- SetState · method · L92-L96 — private void SetState(FileWatchState state)
- Dispose · method · L98-L105 — public void Dispose()
