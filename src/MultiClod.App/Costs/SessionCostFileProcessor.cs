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
    public static SessionCostFileResult ProcessFile(string jsonlPath)
    {
        if (!File.Exists(jsonlPath))
        {
            return new SessionCostFileResult(new Dictionary<string, decimal?>(), null);
        }

        var sidecarPath = SessionCostCacheFile.SidecarPathFor(jsonlPath);
        var sidecar = SessionCostCacheFile.TryLoad(sidecarPath);

        var fileInfo = new FileInfo(jsonlPath);
        var currentLength = fileInfo.Length;
        var currentMtimeUtc = fileInfo.LastWriteTimeUtc;

        // A model previously marked unknown might now have a rate (e.g. mc-update-costs just ran)
        // - if so, force one full reparse so this file gets correctly priced instead of staying
        // stuck at null forever. A null SeenMessageIds marks a sidecar written before per-message
        // dedup existed, whose ModelCostsUsd may already be doubled from the undeduped bug - that
        // also forces a full reparse, the only way to correct an already-poisoned total.
        var needsSelfHeal = sidecar is not null
            && (sidecar.SeenMessageIds is null
                || sidecar.ModelCostsUsd.Any(kvp => kvp.Value is null && ClaudeModelPricing.HasAnyRateFor(kvp.Key)));

        long startOffset;
        Dictionary<string, decimal?> costs;
        string? lastModelSlug;
        HashSet<string> seenMessageIds;

        if (needsSelfHeal || sidecar is null || currentLength < sidecar.LastReadOffset)
        {
            // Full reparse: brand-new sidecar, the source file shrank/was replaced (Claude Code can
            // swap the underlying transcript file mid-session, e.g. on /clear), or a self-heal.
            startOffset = 0;
            costs = new Dictionary<string, decimal?>();
            lastModelSlug = null;
            seenMessageIds = new HashSet<string>(StringComparer.Ordinal);
        }
        else if (currentMtimeUtc == sidecar.SourceLastWriteUtc)
        {
            // Nothing changed since last check - a stat call was enough, no need to open the file.
            return new SessionCostFileResult(sidecar.ModelCostsUsd, sidecar.LastModelSlug);
        }
        else
        {
            startOffset = sidecar.LastReadOffset;
            costs = new Dictionary<string, decimal?>(sidecar.ModelCostsUsd);
            lastModelSlug = sidecar.LastModelSlug;
            seenMessageIds = new HashSet<string>(sidecar.SeenMessageIds ?? [], StringComparer.Ordinal);
        }

        long newOffset;
        try
        {
            newOffset = ReadAndAccumulate(jsonlPath, startOffset, costs, ref lastModelSlug, seenMessageIds);
        }
        catch (IOException)
        {
            // The `claude` CLI process may hold a conflicting lock - treat as "no change this
            // check" rather than faulting; the sidecar is left untouched so the next scheduled
            // check (debounce/backstop) simply retries.
            return new SessionCostFileResult(sidecar?.ModelCostsUsd ?? costs, sidecar?.LastModelSlug ?? lastModelSlug);
        }

        var updated = new SessionCostCacheFile
        {
            LastReadOffset = newOffset,
            SourceLastWriteUtc = currentMtimeUtc,
            ModelCostsUsd = costs,
            LastModelSlug = lastModelSlug,
            SeenMessageIds = seenMessageIds,
        };
        SessionCostCacheFile.Save(sidecarPath, updated);

        return new SessionCostFileResult(costs, lastModelSlug);
    }

    // One-shot instead of buffered across calls, since this routine carries no state between
    // invocations. A trailing torn (non-'\n'-terminated) line is left unconsumed; the returned
    // offset stops right before it so the next check re-reads it in full once the writer finishes
    // the line.
    private static long ReadAndAccumulate(string jsonlPath, long startOffset, Dictionary<string, decimal?> costs, ref string? lastModelSlug, HashSet<string> seenMessageIds)
    {
        using var stream = new FileStream(jsonlPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        stream.Seek(startOffset, SeekOrigin.Begin);

        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        var bytes = buffer.ToArray();

        var (lines, consumedBytes) = JsonlLineSplitter.ExtractCompleteLines(bytes);
        foreach (var line in lines)
        {
            ProcessLine(line, costs, ref lastModelSlug, seenMessageIds);
        }

        return startOffset + consumedBytes;
    }

    // A line that fails to parse as JSON, or isn't an "assistant" line, or has no usable
    // message.usage/model, contributes nothing and never faults the file - same posture as
    // TranscriptLineParser's own handling of lines it doesn't recognize. lastModelSlug is
    // unconditionally overwritten by every recognized line - JSONL is append-only, so the last one
    // processed is always the most recent message.
    private static void ProcessLine(string rawLine, Dictionary<string, decimal?> costs, ref string? lastModelSlug, HashSet<string> seenMessageIds)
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

        lastModelSlug = usageLine.ModelSlug;

        // One API turn with several content blocks (e.g. text + tool_use) is written as multiple
        // consecutive JSONL lines that each repeat that turn's full message.usage - without this,
        // every such turn gets priced once per content block instead of once per turn.
        if (usageLine.MessageId.Length > 0 && !seenMessageIds.Add(usageLine.MessageId))
        {
            return;
        }

        var cost = ClaudeCostCalculator.TryComputeUsd(usageLine.ModelSlug, usageLine.Usage, usageLine.Timestamp);
        StickyNullCostAccumulator.Accumulate(costs, usageLine.ModelSlug, cost);
    }
}

/// <summary>
/// ProcessFile's result: the per-model cost dictionary it always returned, plus the model slug of
/// the last assistant line seen in the file - used by SessionCostMonitorService to drive the
/// session tree's model tier glyph for the main log only.
/// </summary>
internal readonly record struct SessionCostFileResult(IReadOnlyDictionary<string, decimal?> ModelCostsUsd, string? LastModelSlug);
