using System.IO;
using MultiClod.App.Validation;

namespace MultiClod.App.SessionLog;

/// <summary>
/// Live-discovers a session's subagent transcripts under &lt;sessionDir&gt;/subagents/agent-*.jsonl.
/// Raises <see cref="SubagentDiscovered"/> once per file - pre-existing files first (in ascending
/// creation-time order), then any created afterwards - so a caller can maintain its own UI-bound,
/// sorted collection via ordered insert rather than a clear+rebuild. Also raises
/// <see cref="SubagentFileChanged"/> whenever an already-discovered file is written to further, so
/// callers that need to react to growth (not just appearance) don't need their own second watcher
/// on the same directory. Uses the same "wait for directory, then watch it" approach as
/// TranscriptFileTailer (via DirectoryExistenceWatcher), since a session with no subagents yet has
/// no subagents/ directory at all. Plain, dependency-free C# - no WPF/dispatcher coupling - so the
/// caller owns marshalling back to the UI thread, same as TranscriptFileTailer.
/// </summary>
public sealed class SubagentTranscriptWatcher : IDisposable
{
    private readonly string subagentsDirectory;
    private readonly object gate = new();
    private readonly HashSet<string> knownPaths = new(StringComparer.OrdinalIgnoreCase);
    private DirectoryExistenceWatcher? waitingWatcher;
    private FileSystemWatcher? fileSystemWatcher;
    private bool disposed;

    public SubagentTranscriptWatcher(string sessionDirectory)
    {
        this.subagentsDirectory = new ClaudeSessionLayout(sessionDirectory).SubagentsDirectory;

        // Deferred rather than called inline: BeginWaiting can synchronously reach all the way
        // through to OnDirectoryExists if the subagents directory already exists (i.e. agents
        // already ran before this window opened), which would raise SubagentDiscovered for every
        // pre-existing agent before the caller has had any chance to subscribe. Queuing it ensures
        // every event always has a subscriber listening - same fix as TranscriptFileTailer's
        // constructor.
        ThreadPool.QueueUserWorkItem(_ => this.BeginWaiting());
    }

    public event Action<SessionLogSourceViewModel>? SubagentDiscovered;

    public event Action<string>? SubagentFileChanged;

    private void BeginWaiting()
    {
        if (Directory.Exists(this.subagentsDirectory))
        {
            this.OnDirectoryExists();
            return;
        }

        this.waitingWatcher = DirectoryExistenceWatcher.ForDirectory(this.subagentsDirectory, this.OnDirectoryExists);
    }

    private void OnDirectoryExists()
    {
        List<SessionLogSourceViewModel> existing;

        lock (this.gate)
        {
            if (this.disposed)
            {
                return;
            }

            this.waitingWatcher?.Dispose();
            this.waitingWatcher = null;

            existing = Directory.EnumerateFiles(this.subagentsDirectory, "agent-*.jsonl")
                .Select(TryDescribe)
                .Where(source => source is not null)
                .Select(source => source!)
                .OrderBy(source => source.CreatedAtUtc)
                .ToList();

            foreach (var source in existing)
            {
                this.knownPaths.Add(source.FilePath);
            }

            var watcher = new FileSystemWatcher(this.subagentsDirectory, ClaudeSessionLayout.SubagentGlob)
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size,
            };
            watcher.Created += (_, e) => this.OnFileCreated(e.FullPath);
            watcher.Changed += (_, e) => this.OnFileChanged(e.FullPath);
            watcher.EnableRaisingEvents = true;
            this.fileSystemWatcher = watcher;
        }

        foreach (var source in existing)
        {
            this.SubagentDiscovered?.Invoke(source);
        }
    }

    private void OnFileCreated(string path)
    {
        SessionLogSourceViewModel? source;
        lock (this.gate)
        {
            if (this.disposed || !this.knownPaths.Add(path))
            {
                return;
            }

            source = TryDescribe(path);
        }

        if (source is not null)
        {
            this.SubagentDiscovered?.Invoke(source);
        }
    }

    private void OnFileChanged(string path)
    {
        lock (this.gate)
        {
            // Only known files are reported here - a Changed event racing ahead of the matching
            // Created event for a brand-new file is dropped; OnFileCreated will report it via
            // SubagentDiscovered momentarily instead.
            if (this.disposed || !this.knownPaths.Contains(path))
            {
                return;
            }
        }

        this.SubagentFileChanged?.Invoke(path);
    }

    private static SessionLogSourceViewModel? TryDescribe(string path)
    {
        try
        {
            return new SessionLogSourceViewModel(Path.GetFileNameWithoutExtension(path), path, File.GetCreationTimeUtc(path));
        }
        catch (IOException)
        {
            return null;
        }
    }

    public void Dispose()
    {
        lock (this.gate)
        {
            this.disposed = true;
            this.waitingWatcher?.Dispose();
            this.fileSystemWatcher?.Dispose();
        }
    }
}
