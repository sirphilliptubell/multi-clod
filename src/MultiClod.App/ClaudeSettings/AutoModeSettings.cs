using System.Text.Json.Nodes;
using MultiClod.App.ClaudeSettings.Json;

namespace MultiClod.App.ClaudeSettings;

/// <summary>The four prose lists in Claude Code's <c>autoMode</c> settings block.</summary>
internal enum AutoModeListKind
{
    Environment,
    Allow,
    SoftDeny,
    HardDeny,
}

internal static class AutoModeListKinds
{
    public const string AutoModeKey = "autoMode";
    public const string ClassifyAllShellKey = "classifyAllShell";

    /// <summary>Claude Code's marker that extends (rather than replaces) the built-in rules of a list.</summary>
    public const string DefaultsMarker = "$defaults";

    public static readonly IReadOnlyList<AutoModeListKind> All =
        [AutoModeListKind.Environment, AutoModeListKind.Allow, AutoModeListKind.SoftDeny, AutoModeListKind.HardDeny];

    public static string JsonKey(this AutoModeListKind kind) => kind switch
    {
        AutoModeListKind.Environment => "environment",
        AutoModeListKind.Allow => "allow",
        AutoModeListKind.SoftDeny => "soft_deny",
        AutoModeListKind.HardDeny => "hard_deny",
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    public static JsonPath Path(this AutoModeListKind kind) => new(AutoModeKey, kind.JsonKey());
}

/// <summary>
/// One row of an <c>autoMode</c> list. <see cref="Text"/> is null for an element that is not a string
/// (which Claude Code would ignore but the page must not destroy); such rows are shown read-only.
/// <see cref="Index"/> is the element's position in the stored array.
/// </summary>
internal sealed record AutoModeEntry(int Index, string? Text, string RawJson)
{
    public bool IsEditable => this.Text is not null;
}

/// <summary>A list's rows, with the <c>"$defaults"</c> marker split out into <see cref="IncludesDefaults"/>.</summary>
internal sealed record AutoModeList(AutoModeListKind Kind, bool IncludesDefaults, IReadOnlyList<AutoModeEntry> Entries);

internal sealed record AutoModeSettings(IReadOnlyList<AutoModeList> Lists, bool ClassifyAllShell)
{
    public AutoModeList Get(AutoModeListKind kind) => this.Lists.Single(l => l.Kind == kind);
}

/// <summary>Reads the <c>autoMode</c> block out of a settings document, rejecting shapes the page cannot edit safely.</summary>
internal static class AutoModeSettingsParser
{
    /// <exception cref="SettingsFormatException"><c>autoMode</c>, one of its lists, or <c>classifyAllShell</c> has an unexpected type.</exception>
    public static AutoModeSettings Parse(JsonObject root)
    {
        // JSON null is treated like an absent key, the way Claude Code itself would.
        if (!root.TryGetPropertyValue(AutoModeListKinds.AutoModeKey, out var autoModeNode) || autoModeNode is null)
        {
            return new AutoModeSettings(AutoModeListKinds.All.Select(k => new AutoModeList(k, false, [])).ToList(), false);
        }

        if (autoModeNode is not JsonObject autoMode)
        {
            throw new SettingsFormatException($"'{AutoModeListKinds.AutoModeKey}' must be an object.");
        }

        var lists = AutoModeListKinds.All.Select(kind => ParseList(autoMode, kind)).ToList();

        var classifyAllShell = false;
        if (autoMode.TryGetPropertyValue(AutoModeListKinds.ClassifyAllShellKey, out var classifyNode) && classifyNode is not null)
        {
            if (classifyNode is not JsonValue value || !value.TryGetValue<bool>(out classifyAllShell))
            {
                throw new SettingsFormatException($"'{AutoModeListKinds.AutoModeKey}.{AutoModeListKinds.ClassifyAllShellKey}' must be true or false.");
            }
        }

        return new AutoModeSettings(lists, classifyAllShell);
    }

    private static AutoModeList ParseList(JsonObject autoMode, AutoModeListKind kind)
    {
        if (!autoMode.TryGetPropertyValue(kind.JsonKey(), out var node) || node is null)
        {
            return new AutoModeList(kind, false, []);
        }

        if (node is not JsonArray array)
        {
            throw new SettingsFormatException($"'{AutoModeListKinds.AutoModeKey}.{kind.JsonKey()}' must be an array.");
        }

        var includesDefaults = false;
        var entries = new List<AutoModeEntry>();
        for (var i = 0; i < array.Count; i++)
        {
            var element = array[i];
            var text = element is JsonValue value && value.TryGetValue<string>(out var s) ? s : null;
            if (text == AutoModeListKinds.DefaultsMarker)
            {
                includesDefaults = true;
                continue;
            }

            entries.Add(new AutoModeEntry(i, text, element?.ToJsonString() ?? "null"));
        }

        return new AutoModeList(kind, includesDefaults, entries);
    }
}
