namespace MultiClod.App.ClaudeSettings;

/// <summary>
/// The values Claude Code accepts for permissions.defaultMode in its settings files (see
/// https://code.claude.com/docs/en/permission-modes). Deliberately separate from
/// ClaudePermissionMode, which models --permission-mode flags (where Manual is spelled "manual",
/// not "default") and is persisted in multi-clod's own settings. Raw strings rather than an enum,
/// so a mode this app doesn't know yet can still be shown and left alone.
/// </summary>
internal static class ClaudeGlobalPermissionMode
{
    public static IReadOnlyList<(string Value, string Name, string Description)> Known { get; } =
    [
        ("default", "Manual", "ask before every action"),
        ("auto", "Auto", "classifier decides what needs approval"),
        ("acceptEdits", "Accept edits", "file edits are approved automatically"),
        ("plan", "Plan", "research only, no changes"),
        ("dontAsk", "Don't ask", "deny anything not already allowed"),
        ("bypassPermissions", "Bypass permissions", "no prompts at all"),
    ];

    /// <summary>Maps the "manual" alias to the canonical "default"; anything else is unchanged.</summary>
    public static string? Normalize(string? value) => value == "manual" ? "default" : value;

    /// <summary>A short display name - the raw value itself if it isn't a known mode.</summary>
    public static string GetName(string value)
    {
        var normalized = Normalize(value);
        foreach (var mode in Known)
        {
            if (mode.Value == normalized)
            {
                return mode.Name;
            }
        }

        return value;
    }
}
