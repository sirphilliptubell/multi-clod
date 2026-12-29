using System.Collections.Concurrent;
using System.IO;
using System.Runtime.InteropServices;
using MultiClod.App.SessionLog.Parsing;

namespace MultiClod.App.Costs;

/// <summary>
/// Stateless per-file reparse routine: given one JSONL log path, decides (via its sidecar) whether
/// anything changed since last check, reads only the new bytes if so, and returns/persists an
/// updated per-model-slug cost dictionary. No state is carried between calls - everything needed is
/// either the source file itself or its sidecar, so this can be called from any thread at any time
/// with no setup.
/// </summary>
internal static class SessionCostFileProcessor
{
    public static IReadOnlyDictionary<string, decimal?> ProcessFile(string jsonlPath) =>
        ProcessFileWithDays(jsonlPath).ModelCosts;

    // Per-path locks: both the live session monitor and the project-wide scanner can reach the same
    // file, and two concurrent read-modify-write cycles on one sidecar would clobber each other.
    private const int ChunkSize = 256 * 1024;

    private static readonly ConcurrentDictionary<string, object> PathLocks = new(StringComparer.OrdinalIgnoreCase);

    // In-memory memo of the last result per file, keyed by the (length, mtime) it was computed for. The
    // project-wide scanner revisits every log on a timer; without this each visit would open and
    // JSON-parse that log's sidecar just to learn nothing changed. The same instance is handed back
    // while the file is unchanged, so callers can detect "no change" by reference.
    private static readonly ConcurrentDictionary<string, MemoEntry> Memo = new(StringComparer.OrdinalIgnoreCase);

    private sealed record MemoEntry(long Length, DateTime MtimeUtc, SessionFileCosts Costs);

    public static SessionFileCosts ProcessFileWithDays(string jsonlPath)
    {
        lock (PathLocks.GetOrAdd(jsonlPath, _ => new object()))
        {
            var info = new FileInfo(jsonlPath);
            if (info.Exists
                && Memo.TryGetValue(jsonlPath, out var memo)
                && memo.Length == info.Length
                && memo.MtimeUtc == info.LastWriteTimeUtc)
            {
                return memo.Costs;
            }

            var result = ProcessFileWithDaysLocked(jsonlPath);

            // Re-stat after processing: only memoize when the file didn't move underneath us, so a
            // write landing mid-parse is picked up by the next pass instead of being masked.
            var after = new FileInfo(jsonlPath);
            if (after.Exists && after.Length == info.Length && after.LastWriteTimeUtc == info.LastWriteTimeUtc)
            {
                Memo[jsonlPath] = new MemoEntry(info.Length, info.LastWriteTimeUtc, result);
            }
            else
            {
                Memo.TryRemove(jsonlPath, out _);
            }

            return result;
        }
    }

    private static SessionFileCosts ProcessFileWithDaysLocked(string jsonlPath)
    {
        if (!File.Exists(jsonlPath))
        {
            return SessionFileCosts.Empty;
        }

        var sidecarPath = SessionCostCacheFile.SidecarPathFor(jsonlPath);
        var sidecar = SessionCostCacheFile.TryLoad(sidecarPath);

        var fileInfo = new FileInfo(jsonlPath);
        var currentLength = fileInfo.Length;
        var currentMtimeUtc = fileInfo.LastWriteTimeUtc;

        // A model previously marked unknown might now have a rate (e.g. mc-update-costs just ran)
        // - if so, force one full reparse so this file gets correctly priced instead of staying
        // stuck at null forever.
        var needsSelfHeal = sidecar is not null
            && sidecar.ModelCostsUsd.Any(kvp => kvp.Value is null && ClaudeModelPricing.HasAnyRateFor(kvp.Key));

        long startOffset;
        Dictionary<string, decimal?> costs;
        Dictionary<DateOnly, Dictionary<string, decimal?>> days;

        if (needsSelfHeal || sidecar is null || sidecar.DailyCostsUsd is null || currentLength < sidecar.LastReadOffset)
        {
            // Full reparse: brand-new sidecar, the source file shrank/was replaced (Claude Code can
            // swap the underlying transcript file mid-session, e.g. on /clear), or a self-heal.
            startOffset = 0;
            costs = new Dictionary<string, decimal?>();
            days = new Dictionary<DateOnly, Dictionary<string, decimal?>>();
        }
        else if (currentMtimeUtc == sidecar.SourceLastWriteUtc)
        {
            // Nothing changed since last check - a stat call was enough, no need to open the file.
            return new SessionFileCosts(sidecar.ModelCostsUsd, sidecar.DailyCostsUsd!);
        }
        else
        {
            startOffset = sidecar.LastReadOffset;
            costs = new Dictionary<string, decimal?>(sidecar.ModelCostsUsd);
            days = DailyCostBuckets.Copy(sidecar.DailyCostsUsd!);
        }

        long newOffset;
        try
        {
            newOffset = ReadAndAccumulate(jsonlPath, startOffset, costs, days);
        }
        catch (IOException)
        {
            // The `claude` CLI process may hold a conflicting lock - treat as "no change this
            // check" rather than faulting; the sidecar is left untouched so the next scheduled
            // check (debounce/backstop) simply retries.
            return sidecar is { DailyCostsUsd: { } sidecarDays }
                ? new SessionFileCosts(sidecar.ModelCostsUsd, sidecarDays)
                : new SessionFileCosts(costs, days);
        }

        var updated = new SessionCostCacheFile
        {
            LastReadOffset = newOffset,
            SourceLastWriteUtc = currentMtimeUtc,
            ModelCostsUsd = costs,
            DailyCostsUsd = days,
        };
        SessionCostCacheFile.Save(sidecarPath, updated);

        return new SessionFileCosts(costs, days);
    }

    // One-shot instead of buffered across calls, since this routine carries no state between
    // invocations. A trailing torn (non-'\n'-terminated) line is left unconsumed; the returned
    // offset stops right before it so the next check re-reads it in full once the writer finishes
    // the line.
    private static long ReadAndAccumulate(string jsonlPath, long startOffset, Dictionary<string, decimal?> costs, Dictionary<DateOnly, Dictionary<string, decimal?>> days)
    {
        using var stream = new FileStream(jsonlPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, ChunkSize, FileOptions.SequentialScan);
        stream.Seek(startOffset, SeekOrigin.Begin);

        // Streamed in fixed chunks rather than reading the remainder into one big array, so a
        // multi-hundred-MB log never lands on the large object heap (twice, as it used to).
        var chunk = new byte[ChunkSize];
        var pending = new List<byte>();
        long consumedTotal = 0;

        int read;
        while ((read = stream.Read(chunk, 0, chunk.Length)) > 0)
        {
            pending.AddRange(chunk.AsSpan(0, read));

            var (lines, consumedBytes) = JsonlLineSplitter.ExtractCompleteLines(CollectionsMarshal.AsSpan(pending));
            foreach (var line in lines)
            {
                ProcessLine(line, costs, days);
            }

            pending.RemoveRange(0, consumedBytes);
            consumedTotal += consumedBytes;
        }

        // Whatever is left in `pending` is a torn trailing line - left unconsumed so the next check
        // re-reads it in full.
        return startOffset + consumedTotal;
    }

    // A line that fails to parse as JSON, or isn't an "assistant" line, or has no usable
    // message.usage/model, contributes nothing and never faults the file - same posture as
    // TranscriptLineParser's own handling of lines it doesn't recognize.
    private static void ProcessLine(string rawLine, Dictionary<string, decimal?> costs, Dictionary<DateOnly, Dictionary<string, decimal?>> days)
    {
        var parsed = TranscriptLineParser.Parse(rawLine);
        if (!parsed.IsValidJson || parsed.TypeValue != "assistant")
        {
            return;
        }

        if (ClaudeUsageReader.TryRead(parsed.Root) is not { } usageLine || usageLine.ModelSlug.Length == 0)
        {
            return;
        }

        var cost = ClaudeCostCalculator.TryComputeUsd(usageLine.ModelSlug, usageLine.Usage, usageLine.Timestamp);
        StickyNullCostAccumulator.Accumulate(costs, usageLine.ModelSlug, cost);

        // A line with no timestamp can't be placed on a day, so it only feeds the all-time total.
        if (usageLine.Timestamp is { } timestamp)
        {
            DailyCostBuckets.Accumulate(days, timestamp, usageLine.ModelSlug, cost);
        }
    }
}
