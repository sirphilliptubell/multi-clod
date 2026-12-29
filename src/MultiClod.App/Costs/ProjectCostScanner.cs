using System.Diagnostics;
using System.IO;
using MultiClod.App.Context;
using MultiClod.App.Diagnostics;
using MultiClod.App.SessionLog;

namespace MultiClod.App.Costs;

/// <summary>
/// Feeds SubscriptionPeriodCostTracker from every *.jsonl under the Claude projects directory
/// (main logs and subagent logs alike), not just the sessions in the tree, so the period total
/// covers all usage on the machine. Rescans on a fixed interval: a file unchanged since the last
/// pass costs only a stat call (see SessionCostFileProcessor's in-memory memo), and the tracker is
/// only notified for files whose result actually changed, so only new/grown logs do real work. The
/// first pass over a machine with no sidecars is a full parse of everything, which is why this runs
/// on its own background thread, starts after a short delay (so it doesn't compete with session
/// restore) and sleeps briefly after any slow file.
/// </summary>
internal sealed class ProjectCostScanner : IDisposable
{
    private readonly SubscriptionPeriodCostTracker tracker;
    private readonly string projectsRoot;
    private readonly Timer timer;
    private readonly HashSet<string> trackedPaths = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, object> lastDays = new(StringComparer.OrdinalIgnoreCase);
    private int scanning;
    private bool disposed;

    // How often to rescan, and how long to wait before the first pass. Changes only matter for the
    // period-to-date status strip, so there is no need to chase them every couple of seconds.
    internal static readonly TimeSpan DefaultInterval = TimeSpan.FromSeconds(30);
    internal static readonly TimeSpan DefaultInitialDelay = TimeSpan.FromSeconds(10);

    // A file that took longer than this to process (a real parse, not a stat) is followed by a short
    // sleep, so a cold first pass over GBs of logs doesn't saturate the disk and antivirus.
    private static readonly TimeSpan SlowFileThreshold = TimeSpan.FromMilliseconds(25);
    private static readonly TimeSpan SlowFilePause = TimeSpan.FromMilliseconds(15);

    public ProjectCostScanner(SubscriptionPeriodCostTracker tracker, string projectsRoot, TimeSpan interval, TimeSpan? initialDelay = null)
    {
        this.tracker = tracker;
        this.projectsRoot = projectsRoot;
        // An infinite interval means "manual scans only" (tests), so skip the immediate first pass too.
        this.timer = new Timer(_ => this.ScanOnce(), null, interval == Timeout.InfiniteTimeSpan ? Timeout.InfiniteTimeSpan : initialDelay ?? TimeSpan.Zero, interval);
    }

    public ProjectCostScanner(SubscriptionPeriodCostTracker tracker)
        : this(tracker, Path.Combine(ClaudeConfigDirectory.Root, "projects"), DefaultInterval, DefaultInitialDelay)
    {
    }

    public void Dispose()
    {
        this.disposed = true;
        this.timer.Dispose();
    }

    // Overlapping ticks (a slow first pass outlasting the interval) are dropped rather than queued.
    internal void ScanOnce()
    {
        if (Interlocked.Exchange(ref this.scanning, 1) == 1)
        {
            return;
        }

        try
        {
            var passTimer = Stopwatch.StartNew();
            var changedFiles = 0;
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var path in EnumerateLogs(this.projectsRoot))
            {
                if (this.disposed)
                {
                    return;
                }

                seen.Add(path);

                var fileTimer = Stopwatch.StartNew();
                var days = SessionCostFileProcessor.ProcessFileWithDays(path).Days;

                // The processor returns the same instance while a file is unchanged, so reference
                // equality is "nothing to report" - SetFile raises Changed, which refreshes the UI.
                if (!this.lastDays.TryGetValue(path, out var previous) || !ReferenceEquals(previous, days))
                {
                    this.lastDays[path] = days;
                    this.tracker.SetFile(path, days);
                    changedFiles++;
                }

                if (fileTimer.Elapsed > SlowFileThreshold)
                {
                    Thread.Sleep(SlowFilePause);
                }
            }

            // Logs deleted from disk since the last pass stop counting.
            var gone = this.trackedPaths.Where(p => !seen.Contains(p)).ToList();
            this.tracker.RemoveFiles(gone);
            foreach (var path in gone)
            {
                this.lastDays.Remove(path);
            }

            this.trackedPaths.Clear();
            this.trackedPaths.UnionWith(seen);

            // Only worth a log line when something happened - a quiet pass is just stat calls.
            if (changedFiles > 0)
            {
                StartupTimings.Log($"ProjectCostScanner pass: {seen.Count} logs, {changedFiles} changed, {passTimer.ElapsedMilliseconds} ms");
            }
        }
        finally
        {
            Interlocked.Exchange(ref this.scanning, 0);
        }
    }

    private static IEnumerable<string> EnumerateLogs(string root)
    {
        if (!Directory.Exists(root))
        {
            return [];
        }

        try
        {
            return Directory.EnumerateFiles(root, "*.jsonl", SearchOption.AllDirectories).ToList();
        }
        catch (IOException)
        {
            return [];
        }
        catch (UnauthorizedAccessException)
        {
            return [];
        }
    }
}
