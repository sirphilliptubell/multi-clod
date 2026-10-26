using System.IO;
using MultiClod.App.Context;
using MultiClod.App.SessionLog;

namespace MultiClod.App.Costs;

/// <summary>
/// Feeds SubscriptionPeriodCostTracker from every *.jsonl under the Claude projects directory
/// (main logs and subagent logs alike), not just the sessions in the tree, so the period total
/// covers all usage on the machine. Rescans on a fixed interval: a file whose sidecar is current
/// costs only a stat call, so only new/grown logs do real work. The first pass over a machine with
/// no sidecars is a full parse of everything, which is why this runs on its own background thread.
/// </summary>
internal sealed class ProjectCostScanner : IDisposable
{
    private readonly SubscriptionPeriodCostTracker tracker;
    private readonly string projectsRoot;
    private readonly Timer timer;
    private readonly HashSet<string> trackedPaths = new(StringComparer.OrdinalIgnoreCase);
    private int scanning;
    private bool disposed;

    public ProjectCostScanner(SubscriptionPeriodCostTracker tracker, string projectsRoot, TimeSpan interval)
    {
        this.tracker = tracker;
        this.projectsRoot = projectsRoot;
        // An infinite interval means "manual scans only" (tests), so skip the immediate first pass too.
        this.timer = new Timer(_ => this.ScanOnce(), null, interval == Timeout.InfiniteTimeSpan ? Timeout.InfiniteTimeSpan : TimeSpan.Zero, interval);
    }

    public ProjectCostScanner(SubscriptionPeriodCostTracker tracker)
        : this(tracker, Path.Combine(ClaudeConfigDirectory.Root, "projects"), FileWatchTuning.DefaultBackstopInterval)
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
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var path in EnumerateLogs(this.projectsRoot))
            {
                if (this.disposed)
                {
                    return;
                }

                seen.Add(path);
                this.tracker.SetFile(path, SessionCostFileProcessor.ProcessFileWithDays(path).Days);
            }

            // Logs deleted from disk since the last pass stop counting.
            var gone = this.trackedPaths.Where(p => !seen.Contains(p)).ToList();
            this.tracker.RemoveFiles(gone);
            this.trackedPaths.Clear();
            this.trackedPaths.UnionWith(seen);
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
