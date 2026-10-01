using System.IO;
using MultiClod.App.Persistence;

namespace MultiClod.App.Costs;

/// <summary>
/// Sidecar cache next to one JSONL log file ("&lt;name&gt;.jsonl" -> "&lt;name&gt;.mc.json"), so a
/// session's cost doesn't need re-deriving from byte 0 on every app launch. A ModelCostsUsd value
/// is null when that model was seen but had no matching ClaudeModelPricing rate at the time it was
/// read - see SessionCostFileProcessor for how that null gets resolved later (self-heal).
/// </summary>
internal sealed class SessionCostCacheFile
{
    public long LastReadOffset { get; set; }

    // Explicitly UTC (not local) so a comparison against FileInfo.LastWriteTimeUtc is never thrown
    // off by DST or the machine's local timezone.
    public DateTime SourceLastWriteUtc { get; set; }

    public Dictionary<string, decimal?> ModelCostsUsd { get; set; } = new();

    // The model slug of the last assistant line seen in this file, so the tree's model tier glyph
    // (main log only - see SessionCostMonitorService) survives an app restart without needing a
    // full reparse just to re-derive it.
    public string? LastModelSlug { get; set; }

    // message.id of every assistant line already folded into ModelCostsUsd, so a turn whose content
    // blocks are split across several consecutive-ish JSONL lines (each repeating that turn's full
    // usage) only gets priced once. Null (rather than an empty set) specifically marks a sidecar
    // written before this field existed, so SessionCostFileProcessor can tell "never deduped, needs
    // a full reparse to correct already-doubled totals" apart from "deduped, legitimately empty."
    public HashSet<string>? SeenMessageIds { get; set; }

    // "<id>.jsonl" -> "<id>.mc.json"; "agent-<id>.jsonl" -> "agent-<id>.mc.json" - same rule for
    // both the main log and a subagent log, no special-casing needed.
    public static string SidecarPathFor(string jsonlPath) =>
        Path.Combine(
            Path.GetDirectoryName(jsonlPath) ?? string.Empty,
            Path.GetFileNameWithoutExtension(jsonlPath) + ".mc.json");

    public static SessionCostCacheFile? TryLoad(string sidecarPath) =>
        JsonFileStore<SessionCostCacheFile>.TryLoad(sidecarPath);

    public static void Save(string sidecarPath, SessionCostCacheFile data) =>
        JsonFileStore<SessionCostCacheFile>.Save(sidecarPath, data);
}
