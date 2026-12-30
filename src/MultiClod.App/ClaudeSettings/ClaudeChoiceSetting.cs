namespace MultiClod.App.ClaudeSettings;

/// <summary>
/// One option of a setting. <see cref="Json"/> is the value it stands for (see
/// <see cref="ClaudeSettingJson"/>); null leaves the setting out of the file, so that Claude's own
/// default applies.
/// </summary>
internal sealed record ClaudeChoice(string? Json, string Label);

/// <summary>
/// A setting picked from a fixed list, and what each value is called. The keys, values and defaults
/// come from https://code.claude.com/docs/en/settings-reference.
/// </summary>
internal sealed class ClaudeChoiceSetting
{
    public const string OutputStyleKey = "outputStyle";

    private ClaudeChoiceSetting(string key, string defaultLabel, params ClaudeChoice[] choices)
    {
        this.Key = key;
        this.Choices = [new ClaudeChoice(null, defaultLabel), .. choices];
    }

    public static ClaudeChoiceSetting ThinkingSummaries { get; } = OnOff("showThinkingSummaries", isOnByDefault: false);

    public static ClaudeChoiceSetting AutoMemory { get; } = OnOff("autoMemoryEnabled", isOnByDefault: true);

    public static ClaudeChoiceSetting AutoCompact { get; } = OnOff("autoCompactEnabled", isOnByDefault: true);

    public static ClaudeChoiceSetting FileCheckpoints { get; } = OnOff("fileCheckpointingEnabled", isOnByDefault: true);

    public static ClaudeChoiceSetting ContinueAtUsageLimit { get; } = OnOff("autoContinueAtUsageLimit", isOnByDefault: true);

    public static ClaudeChoiceSetting QuestionTimeout { get; } = new(
        "askUserQuestionTimeout",
        "Default (never continue without an answer)",
        Text("never", "Never continue without an answer"),
        Text("60s", "Continue after 60 seconds"),
        Text("5m", "Continue after 5 minutes"),
        Text("10m", "Continue after 10 minutes"));

    public static ClaudeChoiceSetting UpdateChannel { get; } = new(
        "autoUpdatesChannel",
        "Default (latest)",
        Text("latest", "Latest"),
        Text("stable", "Stable"));

    // Leaving this out isn't the same as "default", which overrides the last view.
    public static ClaudeChoiceSetting TranscriptView { get; } = new(
        "viewMode",
        "Not set (Claude uses your last view)",
        Text("default", "Default (tool output shortened)"),
        Text("verbose", "Verbose (full tool output)"),
        Text("focus", "Focus (only your last prompt, a summary and the response)"));

    public static ClaudeChoiceSetting TimeFormat { get; } = new(
        "timeFormat",
        "Default (automatic)",
        Text("12-hour", "12-hour"),
        Text("24-hour", "24-hour"),
        Text("24-hour-utc", "24-hour UTC"))
    {
        DefaultJson = ClaudeSettingJson.FromText("auto"),

        // Claude takes anything with a % for a strftime pattern.
        DescribeOtherText = text => text.Contains('%') ? $"Custom format: {text}" : null,
    };

    public static ClaudeChoiceSetting PromptSuggestions { get; } = OnOff("promptSuggestionEnabled", isOnByDefault: true);

    public static ClaudeChoiceSetting Tips { get; } = OnOff("spinnerTipsEnabled", isOnByDefault: true);

    public static ClaudeChoiceSetting WorkflowSize { get; } = new(
        "workflowSizeGuideline",
        "Default (depends on your plan)",
        Text("small", "Small (fewer than 5 agents)"),
        Text("medium", "Medium (fewer than 10 agents)"),
        Text("large", "Large (fewer than 50 agents)"),
        Text("unrestricted", "Unrestricted"));

    public static ClaudeChoiceSetting ClearContextAfterPlan { get; } = OnOff("showClearContextOnPlanAccept", isOnByDefault: false);

    public static ClaudeChoiceSetting SessionRecap { get; } = OnOff("awaySummaryEnabled", isOnByDefault: true);

    // Whether it's on by default can depend on the user's organization.
    public static ClaudeChoiceSetting RemoteControl { get; } = OnOff("remoteControlAtStartup", "Claude's default");

    // Has no "Off", because false can't turn off a block that another settings file turns on.
    public static ClaudeChoiceSetting BlockOutsideEdits { get; } = new(
        "permissions.blockWritesOutsideWorkingDirectories",
        "Default (off)",
        new ClaudeChoice(ClaudeSettingJson.True, "On"))
    {
        DefaultJson = ClaudeSettingJson.False,
    };

    // Aliases rather than full model IDs, so these follow new model versions by themselves.
    public static ClaudeChoiceSetting Model { get; } = new(
        "model",
        "Your account's default",
        Text("opus", "Opus"),
        Text("sonnet", "Sonnet"),
        Text("haiku", "Haiku"),
        Text("fable", "Fable"),
        Text("opusplan", "Opus for planning, Sonnet for execution"));

    /// <summary>Free text, so it has no choices beyond leaving it out.</summary>
    public static ClaudeChoiceSetting Language { get; } = new("language", "Default");

    // These two have no "On": Claude's own text can only be had by leaving the setting out.
    public static ClaudeChoiceSetting CommitCredit { get; } = AttributionText("attribution.commit");

    public static ClaudeChoiceSetting PullRequestCredit { get; } = AttributionText("attribution.pr");

    public static ClaudeChoiceSetting SessionLink { get; } = OnOff("attribution.sessionUrl", isOnByDefault: true);

    /// <summary>The top-level keys ClaudeUserSettingsStore reads as they are; attribution and permissions are separate.</summary>
    public static IReadOnlyList<string> TopLevelKeys { get; } =
    [
        ThinkingSummaries.Key,
        AutoMemory.Key,
        AutoCompact.Key,
        FileCheckpoints.Key,
        ContinueAtUsageLimit.Key,
        QuestionTimeout.Key,
        UpdateChannel.Key,
        TranscriptView.Key,
        TimeFormat.Key,
        PromptSuggestions.Key,
        Tips.Key,
        WorkflowSize.Key,
        ClearContextAfterPlan.Key,
        SessionRecap.Key,
        RemoteControl.Key,
        Model.Key,
        Language.Key,
        OutputStyleKey,
    ];

    public string Key { get; }

    /// <summary>Everything the user can pick, starting with the default.</summary>
    public IReadOnlyList<ClaudeChoice> Choices { get; }

    /// <summary>A value that means the same as leaving the setting out.</summary>
    private string? DefaultJson { get; init; }

    /// <summary>
    /// What to call text that isn't one of the choices, if the setting can hold other text. Null
    /// for text that Claude wouldn't recognize.
    /// </summary>
    private Func<string, string?>? DescribeOtherText { get; init; }

    /// <summary>Claude's built-in output styles followed by the given personal ones.</summary>
    public static ClaudeChoiceSetting OutputStyle(IEnumerable<string> personalStyles)
    {
        // Claude matches these names case-sensitively.
        string[] builtIn = ["Proactive", "Concise", "Explanatory", "Learning"];
        var names = builtIn.Concat(personalStyles.Where(name => name != "default")).Distinct(StringComparer.Ordinal);
        return new ClaudeChoiceSetting(OutputStyleKey, "Default", [.. names.Select(name => Text(name, name))])
        {
            DefaultJson = ClaudeSettingJson.FromText("default"),

            // Also comes from plugins and projects, so an unlisted name isn't a mistake.
            DescribeOtherText = name => name,
        };
    }

    /// <summary>
    /// The choice a value from the file stands for. For a value that isn't on the list this is a
    /// new one, only meant for showing what the file says.
    /// </summary>
    public ClaudeChoice Resolve(string? json)
    {
        if (json == this.DefaultJson)
        {
            json = null;
        }

        if (this.Choices.FirstOrDefault(choice => choice.Json == json) is { } known)
        {
            return known;
        }

        var text = ClaudeSettingJson.ToText(json);
        if (!string.IsNullOrEmpty(text) && this.DescribeOtherText?.Invoke(text) is { } label)
        {
            return new ClaudeChoice(json, label);
        }

        // Quotes are only left on where they are the problem: "true" isn't true.
        var expectsText = this.Choices.All(choice => choice.Json is null || choice.Json.StartsWith('"'));
        return Unrecognized(json!, expectsText && !string.IsNullOrEmpty(text) ? text : json!);
    }

    public static ClaudeChoice Unrecognized(string json, string? shownAs = null) => new(json, $"{shownAs ?? json} (not recognized)");

    private static ClaudeChoice Text(string value, string label) => new(ClaudeSettingJson.FromText(value), label);

    private static ClaudeChoiceSetting OnOff(string key, bool isOnByDefault) =>
        OnOff(key, isOnByDefault ? "Default (on)" : "Default (off)");

    private static ClaudeChoiceSetting OnOff(string key, string defaultLabel) => new(
        key,
        defaultLabel,
        new ClaudeChoice(ClaudeSettingJson.True, "On"),
        new ClaudeChoice(ClaudeSettingJson.False, "Off"));

    private static ClaudeChoiceSetting AttributionText(string key) => new(key, "Default (on)", Text(string.Empty, "Off"))
    {
        DescribeOtherText = _ => "Custom text (set in the file)",
    };
}
