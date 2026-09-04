using System.IO;
using System.Runtime.InteropServices;
using MultiClod.App.SessionLog.Parsing;

namespace MultiClod.App.SessionLog.Tailing;

/// <summary>
/// State machine a TranscriptFileTailer walks through - the first two states cover the
/// never-started-session case (its project directory, or the transcript file itself, doesn't
/// exist yet), using cheap polling via DirectoryExistenceWatcher; only Tailing uses a
/// FileSystemWatcher.
/// </summary>
public enum TranscriptTailerState
{
    WaitingForDirectory,
    WaitingForFile,
    Tailing,
}

/// <summary>
/// Live-tails one JSONL file from byte offset 0 onward, emitting only complete ('\n'-terminated)
/// lines - a line that's mid-write when read is left buffered for the next pass rather than
/// emitted truncated. FileSystemWatcher (debounced) drives normal updates once tailing; a coarse
/// poll is a backstop for FSW's documented event-coalescing/overflow gaps under write bursts. Must
/// tolerate the separate `claude` CLI process holding the file open for write (FileShare.ReadWrite).
/// Plain, dependency-free C# by design - no WPF/dispatcher coupling - so callers (e.g.
/// TranscriptViewerControl) own marshalling events back to the UI thread.
/// </summary>
public sealed class TranscriptFileTailer : IDisposable
{
    private const int MaxConsecutiveIoFailures = 5;
    private static readonly TimeSpan DebounceDelay = FileWatchTuning.DefaultDebounceDelay;
    private static readonly TimeSpan BackstopPollInterval = FileWatchTuning.DefaultBackstopInterval;

    private readonly string filePath;
    private readonly object gate = new();
    private readonly List<byte> pendingBytes = new();
    private readonly FileChangeWatcher fileChangeWatcher;

    private Timer? debounceTimer;
    private Timer? backstopTimer;
    private long offset;
    private int consecutiveIoFailures;
    private bool disposed;

    public TranscriptFileTailer(string filePath)
    {
        this.filePath = filePath;

        // FileChangeWatcher already defers its own first step off-thread (for the same
        // "don't raise events before a subscriber can attach" reason this class used to defer
        // BeginWaiting itself), so subscribing here is safe.
        this.fileChangeWatcher = new FileChangeWatcher(filePath);
        this.fileChangeWatcher.StateChanged += this.OnWatcherStateChanged;
        this.fileChangeWatcher.Changed += this.ScheduleRead;
    }

    public event Action<TranscriptTailerState>? StateChanged;

    public event Action<IReadOnlyList<string>>? LinesAvailable;

    // Raised with true once MaxConsecutiveIoFailures consecutive read attempts fail, and with
    // false the next time a read succeeds - lets a viewer show/hide a "lost access, retrying"
    // status row without treating one transient lock (expected - the CLI holds this file open for
    // write) as an error.
    public event Action<bool>? AccessProblemChanged;

    public TranscriptTailerState State { get; private set; } = TranscriptTailerState.WaitingForDirectory;

    // FileChangeWatcher already covers WaitingForDirectory/WaitingForFile identically; only the
    // Watching -> Tailing transition needs local work, since that's when this class's own
    // debounce/backstop timers and initial read need to start.
    private void OnWatcherStateChanged(FileWatchState state)
    {
        if (state != FileWatchState.Watching)
        {
            this.SetState(state == FileWatchState.WaitingForDirectory
                ? TranscriptTailerState.WaitingForDirectory
                : TranscriptTailerState.WaitingForFile);
            return;
        }

        // StartTailing() (which constructs the debounce/backstop timers) must run before SetState
        // raises StateChanged - a listener reacting to the Tailing state (e.g. disposing this
        // tailer and deleting its directory, as tests do) can otherwise race ahead of the timers'
        // own construction.
        this.StartTailing();
        this.SetState(TranscriptTailerState.Tailing);
    }

    private void StartTailing()
    {
        // Debounce/backstop timers are created (infinite due time) before the first read, so
        // ScheduleRead can never run against a not-yet-assigned timer.
        this.debounceTimer = new Timer(_ => this.ReadNewLines(), null, Timeout.Infinite, Timeout.Infinite);
        this.backstopTimer = new Timer(_ => this.ReadNewLines(), null, BackstopPollInterval, BackstopPollInterval);

        this.ReadNewLines();
    }

    private void ScheduleRead()
    {
        lock (this.gate)
        {
            this.debounceTimer?.Change(DebounceDelay, Timeout.InfiniteTimeSpan);
        }
    }

    private void ReadNewLines()
    {
        lock (this.gate)
        {
            if (this.disposed)
            {
                return;
            }

            try
            {
                using var stream = new FileStream(this.filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

                // The file was truncated or replaced entirely (e.g. /clear rewrites it) - restart
                // from the top rather than seeking past the end.
                if (stream.Length < this.offset)
                {
                    this.offset = 0;
                    this.pendingBytes.Clear();
                }

                stream.Seek(this.offset, SeekOrigin.Begin);
                using var buffer = new MemoryStream();
                stream.CopyTo(buffer);
                var newBytes = buffer.ToArray();
                this.offset += newBytes.Length;
                this.pendingBytes.AddRange(newBytes);

                var completeLines = this.ExtractCompleteLines();

                this.consecutiveIoFailures = 0;
                this.AccessProblemChanged?.Invoke(false);

                if (completeLines.Count > 0)
                {
                    this.LinesAvailable?.Invoke(completeLines);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                this.consecutiveIoFailures++;
                if (this.consecutiveIoFailures == MaxConsecutiveIoFailures)
                {
                    this.AccessProblemChanged?.Invoke(true);
                }
            }
        }
    }

    // Keeps any trailing torn line buffered for the next pass instead of emitting it truncated.
    private IReadOnlyList<string> ExtractCompleteLines()
    {
        var (lines, consumedBytes) = JsonlLineSplitter.ExtractCompleteLines(CollectionsMarshal.AsSpan(this.pendingBytes));
        this.pendingBytes.RemoveRange(0, consumedBytes);
        return lines;
    }

    private void SetState(TranscriptTailerState state)
    {
        this.State = state;
        this.StateChanged?.Invoke(state);
    }

    public void Dispose()
    {
        lock (this.gate)
        {
            this.disposed = true;
            this.fileChangeWatcher.Dispose();
            this.debounceTimer?.Dispose();
            this.backstopTimer?.Dispose();
        }
    }
}
