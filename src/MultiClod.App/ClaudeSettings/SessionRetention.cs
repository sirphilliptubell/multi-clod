using System.Globalization;

namespace MultiClod.App.ClaudeSettings;

/// <summary>
/// How long Claude Code keeps session history before deleting it - its cleanupPeriodDays setting
/// (see https://code.claude.com/docs/en/settings-reference). One of: absent (Claude's default
/// applies), a usable number of days, or a value from the file that isn't one
/// (<see cref="InvalidText"/>), kept only so it can be shown to the user.
/// </summary>
internal readonly record struct SessionRetention
{
    /// <summary>What Claude Code uses when the setting is absent.</summary>
    public const int ClaudeDefaultDays = 30;

    public const int MinDays = 1;

    /// <summary>
    /// Our own limit, not Claude's (which documents none) - about 100 years, comfortably inside
    /// what date arithmetic can handle.
    /// </summary>
    public const int MaxDays = 36500;

    /// <summary>The periods offered directly in the UI; anything else is "Custom".</summary>
    public static IReadOnlyList<int> PresetDays { get; } = [30, 60, 90, 180, 365];

    public int? Days { get; private init; }

    public string? InvalidText { get; private init; }

    public static SessionRetention Default => default;

    public bool IsDefault => this.Days is null && this.InvalidText is null;

    // Claude pauses its cleanup while the value is invalid, so nothing is being deleted in that
    // state - replacing it with any valid period can only make retention shorter.
    private int EffectiveDays => this.InvalidText is not null ? int.MaxValue : this.Days ?? ClaudeDefaultDays;

    public static SessionRetention FromDays(int days) => days is >= MinDays and <= MaxDays
        ? new SessionRetention { Days = days }
        : throw new ArgumentOutOfRangeException(nameof(days));

    public static SessionRetention Invalid(string text) => new() { InvalidText = text };

    /// <summary>Parses what the user typed into the custom field - a whole number in range.</summary>
    public static bool TryParseCustom(string text, out SessionRetention retention)
    {
        const NumberStyles Styles = NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;
        if (int.TryParse(text, Styles, CultureInfo.InvariantCulture, out var days) && days is >= MinDays and <= MaxDays)
        {
            retention = FromDays(days);
            return true;
        }

        retention = default;
        return false;
    }

    /// <summary>
    /// Whether switching from <paramref name="current"/> to this could make Claude delete history
    /// it would otherwise have kept.
    /// </summary>
    public bool IsShorterThan(SessionRetention current) => this.EffectiveDays < current.EffectiveDays;
}
