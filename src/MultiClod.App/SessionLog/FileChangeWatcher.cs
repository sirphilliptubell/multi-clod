using System.IO;

namespace MultiClod.App.SessionLog;

public enum FileWatchState
{
    WaitingForDirectory,
    WaitingForFile,
    Watching,
}

/// <summary>
/// Waits for a file (and its containing directory) to exist via DirectoryExistenceWatcher, then
/// owns a FileSystemWatcher on it and raises a raw (undebounced) Changed event on every
/// Changed/Created notification - the "wait, then watch" shape shared by TranscriptFileTailer,
/// SessionCostMonitorService, and TreeSnapshotWatcher. Debounce/backstop policy is deliberately
/// left to each caller, since it differs per watcher (single-key timer vs. per-path dictionary vs.
/// service-wide batching) - only the identical wait/FileSystemWatcher/dispose plumbing lives here.
/// Plain, dependency-free C# (no WPF/dispatcher coupling), matching its callers' own convention.
/// </summary>
public sealed class FileChangeWatcher : IDisposable
{
    private readonly string filePath;
    private readonly object gate = new();

    private DirectoryExistenceWatcher? waitingWatcher;
    private FileSystemWatcher? fileSystemWatcher;

    public FileChangeWatcher(string filePath)
    {
        this.filePath = filePath;

        // Deferred rather than called inline: BeginWaiting can synchronously reach all the way
        // through to OnFileExists if the file already exists, which would raise StateChanged before
        // the caller has had any chance to subscribe. Queuing it ensures every event always has a
        // subscriber listening - same fix as TranscriptFileTailer/SubagentTranscriptWatcher's own
        // constructors.
        ThreadPool.QueueUserWorkItem(_ => this.BeginWaiting());
    }

    public event Action<FileWatchState>? StateChanged;

    public event Action? Changed;

    public FileWatchState State { get; private set; } = FileWatchState.WaitingForDirectory;

    private void BeginWaiting()
    {
        var directory = Path.GetDirectoryName(this.filePath);
        if (directory is { Length: > 0 } && !Directory.Exists(directory))
        {
            this.SetState(FileWatchState.WaitingForDirectory);
            this.waitingWatcher = DirectoryExistenceWatcher.ForDirectory(directory, this.OnDirectoryExists);
            return;
        }

        this.OnDirectoryExists();
    }

    private void OnDirectoryExists()
    {
        this.waitingWatcher?.Dispose();
        this.waitingWatcher = null;

        if (!File.Exists(this.filePath))
        {
            this.SetState(FileWatchState.WaitingForFile);
            this.waitingWatcher = DirectoryExistenceWatcher.ForFile(this.filePath, this.OnFileExists);
            return;
        }

        this.OnFileExists();
    }

    private void OnFileExists()
    {
        this.waitingWatcher?.Dispose();
        this.waitingWatcher = null;

        var directory = Path.GetDirectoryName(this.filePath)!;
        var fileName = Path.GetFileName(this.filePath);

        var watcher = new FileSystemWatcher(directory, fileName) { NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size };
        watcher.Changed += (_, _) => this.Changed?.Invoke();
        watcher.Created += (_, _) => this.Changed?.Invoke();
        watcher.EnableRaisingEvents = true;
        this.fileSystemWatcher = watcher;

        this.SetState(FileWatchState.Watching);
    }

    private void SetState(FileWatchState state)
    {
        this.State = state;
        this.StateChanged?.Invoke(state);
    }

    public void Dispose()
    {
        lock (this.gate)
        {
            this.waitingWatcher?.Dispose();
            this.fileSystemWatcher?.Dispose();
        }
    }
}
