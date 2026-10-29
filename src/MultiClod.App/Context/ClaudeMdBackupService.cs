using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace MultiClod.App.Context;

/// <summary>
/// Keeps an append-only, timestamped history of the user-level CLAUDE.md and every file in its
/// @import tree, so a file that gets deleted, truncated or overwritten by some other tool can be
/// recovered. Backs everything up once on <see cref="Start"/>, then again whenever a watched file's
/// content changes - skipping any file whose content already matches its newest backup, and never
/// deleting or overwriting an existing backup.
/// Takes every path/clock as a constructor argument, mirroring ContextTreeBuilder, so tests can
/// point it at scratch directories instead of the real ~/.claude and ~/.multi-clod.
/// </summary>
internal sealed partial class ClaudeMdBackupService : IDisposable
{
    private const string RootFilePrefix = "claude";
    private const int ReadAttempts = 5;
    private static readonly TimeSpan ReadRetryDelay = TimeSpan.FromMilliseconds(100);

    [GeneratedRegex(@"^(?<stamp>\d{8}T\d{6}Z)(-(?<seq>\d+))?$")]
    private static partial Regex StampRegex();

    private readonly string claudeMdPath;
    private readonly string backupRoot;
    private readonly TimeSpan debounce;
    private readonly Func<DateTime> utcNow;
    private readonly Action<string>? log;

    // Guards scanning, the watcher set, and the running flag - a scan triggered by the watcher's own
    // events can overlap Stop/Dispose otherwise.
    private readonly object gate = new();
    private readonly Dictionary<string, FileSystemWatcher> watchers = new(StringComparer.OrdinalIgnoreCase);
    private HashSet<string> watchedFiles = new(StringComparer.OrdinalIgnoreCase);
    private Timer? debounceTimer;
    private bool running;

    /// <param name="claudeMdPath">The user-level CLAUDE.md to back up (and resolve @imports from).</param>
    /// <param name="backupRoot">The claude.md backups folder itself, e.g. ~/.multi-clod/backups/claude.md.</param>
    /// <param name="debounce">How long to wait after the last change event before scanning, so one save yields one backup.</param>
    public ClaudeMdBackupService(string claudeMdPath, string backupRoot, TimeSpan debounce, Func<DateTime>? utcNow = null, Action<string>? log = null)
    {
        this.claudeMdPath = claudeMdPath;
        this.backupRoot = backupRoot;
        this.debounce = debounce;
        this.utcNow = utcNow ?? (() => DateTime.UtcNow);
        this.log = log;
    }

    /// <summary>
    /// Begins watching and queues an immediate scan (off the calling thread). Safe to call again
    /// while already running - that just triggers another scan, e.g. when the setting is toggled
    /// back on.
    /// </summary>
    public void Start()
    {
        lock (this.gate)
        {
            this.running = true;
            this.debounceTimer ??= new Timer(_ => this.OnDebounceElapsed(), null, Timeout.Infinite, Timeout.Infinite);
            this.debounceTimer.Change(TimeSpan.Zero, Timeout.InfiniteTimeSpan);
        }
    }

    public void Stop()
    {
        lock (this.gate)
        {
            this.running = false;
            this.debounceTimer?.Change(Timeout.Infinite, Timeout.Infinite);
            this.DisposeWatchers();
        }
    }

    public void Dispose()
    {
        this.Stop();
        lock (this.gate)
        {
            this.debounceTimer?.Dispose();
            this.debounceTimer = null;
        }
    }

    /// <summary>
    /// Backs up every file in the current @import tree whose content differs from its newest backup,
    /// then re-syncs the watched directories to that tree (so a newly added @import starts being
    /// watched). Never throws - see <see cref="BackUpFile"/>.
    /// </summary>
    public void Scan()
    {
        lock (this.gate)
        {
            var files = this.ResolveTreeFiles();

            // Watchers first: an edit landing between the backup below and a watcher being created
            // afterwards would otherwise never be noticed. An edit during the scan itself just
            // schedules one more (deduplicated) scan.
            if (this.running)
            {
                this.ReconcileWatchers(files.Select(f => f.Path));
            }

            foreach (var (path, isRoot) in files.Where(f => File.Exists(f.Path)))
            {
                this.BackUpFile(path, isRoot);
            }
        }
    }

    private void OnDebounceElapsed()
    {
        lock (this.gate)
        {
            if (!this.running)
            {
                return;
            }
        }

        this.Scan();
    }

    private void ScheduleScan()
    {
        lock (this.gate)
        {
            if (this.running)
            {
                this.debounceTimer?.Change(this.debounce, Timeout.InfiniteTimeSpan);
            }
        }
    }

    // Includes missing nodes (for the root, so its creation is noticed) - only existing ones are
    // backed up. Distinct by path because a file imported from two branches appears twice.
    private List<(string Path, bool IsRoot)> ResolveTreeFiles()
    {
        var result = new List<(string, bool)> { (this.claudeMdPath, true) };
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { this.claudeMdPath };

        try
        {
            var stack = new Stack<ContextFileNodeViewModel>();
            stack.Push(ContextTreeBuilder.BuildRoot(this.claudeMdPath));

            while (stack.Count > 0)
            {
                var node = stack.Pop();

                if (seen.Add(node.ResolvedPath))
                {
                    result.Add((node.ResolvedPath, false));
                }

                foreach (var child in node.Children.OfType<ContextFileNodeViewModel>())
                {
                    stack.Push(child);
                }
            }
        }
        catch (Exception ex)
        {
            // A failed tree resolve still leaves the root in the list, so it keeps being backed up.
            this.log?.Invoke($"Resolving the @import tree failed: {ex.Message}");
        }

        return result;
    }

    private void BackUpFile(string path, bool isRoot)
    {
        try
        {
            var content = ReadWithRetry(path);
            if (content is null)
            {
                return;
            }

            var (directory, prefix) = this.BackupLocation(path, isRoot);
            Directory.CreateDirectory(directory);

            var newest = FindNewestBackup(directory, prefix);
            if (newest is not null && SHA256.HashData(content).AsSpan().SequenceEqual(SHA256.HashData(File.ReadAllBytes(newest))))
            {
                return;
            }

            var target = this.NextBackupPath(directory, prefix);
            var temp = Path.Combine(directory, $"{Guid.NewGuid():N}.tmp");
            File.WriteAllBytes(temp, content);
            File.Move(temp, target);
            this.log?.Invoke($"Backed up {path} to {target}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Best-effort - the next change event (or app start) simply retries.
            this.log?.Invoke($"Backing up {path} failed: {ex.Message}");
        }
    }

    // The path hash keeps same-named imports from different directories in separate folders.
    private (string Directory, string Prefix) BackupLocation(string path, bool isRoot)
    {
        if (isRoot)
        {
            return (this.backupRoot, RootFilePrefix);
        }

        var stem = Path.GetFileNameWithoutExtension(path);
        var pathHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Path.GetFullPath(path).ToLowerInvariant())))[..8].ToLowerInvariant();
        return (Path.Combine(this.backupRoot, "imports", $"{stem}-{pathHash}"), stem);
    }

    // The current file contents, or null if it vanished or stayed locked after a few short retries.
    private byte[]? ReadWithRetry(string path)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var buffer = new MemoryStream();
                stream.CopyTo(buffer);
                return buffer.ToArray();
            }
            catch (FileNotFoundException)
            {
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                return null;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                if (attempt >= ReadAttempts)
                {
                    this.log?.Invoke($"Could not read {path}: {ex.Message}");
                    return null;
                }

                Thread.Sleep(ReadRetryDelay);
            }
        }
    }

    // Names sort by (stamp, sequence) rather than as plain strings: a same-second collision's "-2"
    // suffix would otherwise sort before the unsuffixed name it follows.
    private static string? FindNewestBackup(string directory, string prefix)
    {
        if (!Directory.Exists(directory))
        {
            return null;
        }

        return Directory.EnumerateFiles(directory)
            .Select(path => (Path: path, Key: ParseBackupKey(Path.GetFileName(path), prefix)))
            .Where(entry => entry.Key is not null)
            .OrderBy(entry => entry.Key!.Value.Stamp, StringComparer.Ordinal)
            .ThenBy(entry => entry.Key!.Value.Sequence)
            .Select(entry => entry.Path)
            .LastOrDefault();
    }

    private static (string Stamp, int Sequence)? ParseBackupKey(string fileName, string prefix)
    {
        if (!fileName.StartsWith(prefix + ".", StringComparison.Ordinal) || !fileName.EndsWith(".md", StringComparison.Ordinal))
        {
            return null;
        }

        var middle = fileName[(prefix.Length + 1)..^".md".Length];
        var match = StampRegex().Match(middle);
        if (!match.Success)
        {
            return null;
        }

        var sequence = match.Groups["seq"].Success ? int.Parse(match.Groups["seq"].Value, CultureInfo.InvariantCulture) : 1;
        return (match.Groups["stamp"].Value, sequence);
    }

    private string NextBackupPath(string directory, string prefix)
    {
        var stamp = this.utcNow().ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);
        var candidate = Path.Combine(directory, $"{prefix}.{stamp}.md");

        for (var sequence = 2; File.Exists(candidate); sequence++)
        {
            candidate = Path.Combine(directory, $"{prefix}.{stamp}-{sequence}.md");
        }

        return candidate;
    }

    // Watches parent directories, not the files themselves, so delete-and-recreate and
    // write-temp-then-rename saves (which replace the file's identity) are still noticed. A
    // directory that doesn't exist yet is skipped - the next scan retries.
    private void ReconcileWatchers(IEnumerable<string> filePaths)
    {
        this.watchedFiles = new HashSet<string>(filePaths, StringComparer.OrdinalIgnoreCase);
        var directories = this.watchedFiles
            .Select(Path.GetDirectoryName)
            .Where(dir => !string.IsNullOrEmpty(dir) && Directory.Exists(dir))
            .Select(dir => dir!)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var stale in this.watchers.Keys.Where(dir => !directories.Contains(dir)).ToList())
        {
            this.watchers[stale].Dispose();
            this.watchers.Remove(stale);
        }

        foreach (var directory in directories.Where(dir => !this.watchers.ContainsKey(dir)))
        {
            try
            {
                var watcher = new FileSystemWatcher(directory)
                {
                    NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.Size | NotifyFilters.CreationTime,
                };
                watcher.Changed += this.OnFileEvent;
                watcher.Created += this.OnFileEvent;
                watcher.Deleted += this.OnFileEvent;
                watcher.Renamed += this.OnFileRenamed;
                watcher.Error += (_, _) => this.ScheduleScan();
                watcher.EnableRaisingEvents = true;
                this.watchers[directory] = watcher;
            }
            catch (Exception ex) when (ex is IOException or ArgumentException or UnauthorizedAccessException)
            {
                this.log?.Invoke($"Could not watch {directory}: {ex.Message}");
            }
        }
    }

    private void DisposeWatchers()
    {
        foreach (var watcher in this.watchers.Values)
        {
            watcher.Dispose();
        }

        this.watchers.Clear();
    }

    private void OnFileEvent(object sender, FileSystemEventArgs e)
    {
        if (this.IsWatched(e.FullPath))
        {
            this.ScheduleScan();
        }
    }

    private void OnFileRenamed(object sender, RenamedEventArgs e)
    {
        if (this.IsWatched(e.FullPath) || this.IsWatched(e.OldFullPath))
        {
            this.ScheduleScan();
        }
    }

    private bool IsWatched(string fullPath)
    {
        lock (this.gate)
        {
            return this.watchedFiles.Contains(fullPath);
        }
    }
}
