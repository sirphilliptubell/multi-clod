using System.IO;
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
        ProcessFileWithBuckets(jsonlPath).ModelCosts;

    public static SessionFileCosts ProcessFileWithBuckets(string jsonlPath)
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
        Dictionary<DateTime, Dictionary<string, decimal?>> buckets;

        if (needsSelfHeal || sidecar is null || sidecar.PeriodCostsUsd is null || currentLength < sidecar.LastReadOffset)
        {
            // Full reparse: brand-new sidecar, the source file shrank/was replaced (Claude Code can
            // swap the underlying transcript file mid-session, e.g. on /clear), or a self-heal.
            startOffset = 0;
            costs = new Dictionary<string, decimal?>();
            buckets = new Dictionary<DateTime, Dictionary<string, decimal?>>();
        }
        else if (currentMtimeUtc == sidecar.SourceLastWriteUtc)
        {
            // Nothing changed since last check - a stat call was enough, no need to open the file.
            return new SessionFileCosts(sidecar.ModelCostsUsd, sidecar.PeriodCostsUsd!);
        }
        else
        {
            startOffset = sidecar.LastReadOffset;
            costs = new Dictionary<string, decimal?>(sidecar.ModelCostsUsd);
            buckets = PeriodCostBuckets.Copy(sidecar.PeriodCostsUsd!);
        }

        long newOffset;
        try
        {
            newOffset = ReadAndAccumulate(jsonlPath, startOffset, costs, buckets);
        }
        catch (IOException)
        {
            // The `claude` CLI process may hold a conflicting lock - treat as "no change this
            // check" rather than faulting; the sidecar is left untouched so the next scheduled
            // check (debounce/backstop) simply retries.
            return sidecar is { PeriodCostsUsd: { } sidecarBuckets }
                ? new SessionFileCosts(sidecar.ModelCostsUsd, sidecarBuckets)
                : new SessionFileCosts(costs, buckets);
        }

        var updated = new SessionCostCacheFile
        {
            LastReadOffset = newOffset,
            SourceLastWriteUtc = currentMtimeUtc,
            ModelCostsUsd = costs,
            PeriodCostsUsd = buckets,
        };
        SessionCostCacheFile.Save(sidecarPath, updated);

        return new SessionFileCosts(costs, buckets);
    }

    // One-shot instead of buffered across calls, since this routine carries no state between
    // invocations. A trailing torn (non-'\n'-terminated) line is left unconsumed; the returned
    // offset stops right before it so the next check re-reads it in full once the writer finishes
    // the line.
    private static long ReadAndAccumulate(string jsonlPath, long startOffset, Dictionary<string, decimal?> costs, Dictionary<DateTime, Dictionary<string, decimal?>> buckets)
    {
        using var stream = new FileStream(jsonlPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        stream.Seek(startOffset, SeekOrigin.Begin);

        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        var bytes = buffer.ToArray();

        var (lines, consumedBytes) = JsonlLineSplitter.ExtractCompleteLines(bytes);
        foreach (var line in lines)
        {
            ProcessLine(line, costs, buckets);
        }

        return startOffset + consumedBytes;
    }

    // A line that fails to parse as JSON, or isn't an "assistant" line, or has no usable
    // message.usage/model, contributes nothing and never faults the file - same posture as
    // TranscriptLineParser's own handling of lines it doesn't recognize.
    private static void ProcessLine(string rawLine, Dictionary<string, decimal?> costs, Dictionary<DateTime, Dictionary<string, decimal?>> buckets)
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

        // A line with no timestamp can't be placed in a period, so it only feeds the all-time total.
        if (usageLine.Timestamp is { } timestamp)
        {
            PeriodCostBuckets.Accumulate(buckets, timestamp, usageLine.ModelSlug, cost);
        }
    }
}
