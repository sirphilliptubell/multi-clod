using System.IO;
using System.Runtime.InteropServices;
using MultiClod.App.SessionLog;
using MultiClod.App.SessionLog.Parsing;

namespace MultiClod.App.Provisioning;

public enum ProvisioningLogTailerState
{
    WaitingForFile,
    Tailing,
}

/// <summary>
/// Live-tails a provisioning log (see SessionProvisioningService) from byte offset 0 onward -
/// structurally a near-copy of SessionLog.Tailing.TranscriptFileTailer, minus the two-state
/// WaitingForDirectory/WaitingForFile split (a provisioning log's own directory,
/// provisioning-logs\, is created once up front rather than per-session, so it always exists by
/// the time any session's log path is handed out) and using JsonlLineSplitter purely as a
/// byte-level line splitter (it has no actual JSON awareness) rather than for JSONL specifically.
/// Must tolerate SessionProvisioningService's own process still holding the file open for write
/// (FileShare.ReadWrite), same as the transcript tailer tolerates the `claude` CLI.
/// </summary>
public sealed class ProvisioningLogTailer : IDisposable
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

    public ProvisioningLogTailer(string filePath)
    {
        this.filePath = filePath;
        this.fileChangeWatcher = new FileChangeWatcher(filePath);
        this.fileChangeWatcher.StateChanged += this.OnWatcherStateChanged;
        this.fileChangeWatcher.Changed += this.ScheduleRead;
    }

    public event Action<ProvisioningLogTailerState>? StateChanged;

    public event Action<IReadOnlyList<string>>? LinesAvailable;

    public ProvisioningLogTailerState State { get; private set; } = ProvisioningLogTailerState.WaitingForFile;

    private void OnWatcherStateChanged(FileWatchState state)
    {
        if (state != FileWatchState.Watching)
        {
            this.SetState(ProvisioningLogTailerState.WaitingForFile);
            return;
        }

        this.StartTailing();
        this.SetState(ProvisioningLogTailerState.Tailing);
    }

    private void StartTailing()
    {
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

                if (completeLines.Count > 0)
                {
                    this.LinesAvailable?.Invoke(completeLines);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                this.consecutiveIoFailures++;
            }
        }
    }

    private IReadOnlyList<string> ExtractCompleteLines()
    {
        var (lines, consumedBytes) = JsonlLineSplitter.ExtractCompleteLines(CollectionsMarshal.AsSpan(this.pendingBytes));
        this.pendingBytes.RemoveRange(0, consumedBytes);
        return lines;
    }

    private void SetState(ProvisioningLogTailerState state)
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
