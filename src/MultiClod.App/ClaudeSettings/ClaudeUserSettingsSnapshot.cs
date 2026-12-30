namespace MultiClod.App.ClaudeSettings;

/// <summary>
/// What Claude's user-level settings.json said at one moment. When <see cref="Error"/> is set the
/// file can't be used (and must not be written to), and the other values are meaningless.
/// </summary>
internal sealed record ClaudeUserSettingsSnapshot
{
    public string? Error { get; init; }

    public SessionRetention Retention { get; init; }

    /// <summary>Raw permissions.defaultMode value; null when absent.</summary>
    public string? DefaultPermissionMode { get; init; }

    /// <summary>JSON value of permissions.blockWritesOutsideWorkingDirectories; null when absent.</summary>
    public string? BlockOutsideEdits { get; init; }

    /// <summary>
    /// The JSON values (see <see cref="ClaudeSettingJson"/>) of ClaudeChoiceSetting.TopLevelKeys,
    /// without the absent ones.
    /// </summary>
    public IReadOnlyDictionary<string, string> Values { get; init; } = new Dictionary<string, string>();

    public ClaudeAttribution Attribution { get; init; } = new();

    public string? GetValue(string key) => this.Values.GetValueOrDefault(key);
}
