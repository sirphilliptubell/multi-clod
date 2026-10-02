# src/MultiClod.App/ClaudeSettings/AutoModeSettings.cs

- AutoModeListKind · enum · L7-L13 — internal enum AutoModeListKind
- AutoModeListKinds · class · L15-L36 — internal static class AutoModeListKinds
- JsonKey · method · L26-L33 — public static string JsonKey(this AutoModeListKind kind) => kind switch
- Path · method · L35-L35 — public static JsonPath Path(this AutoModeListKind kind) => new(AutoModeKey, kind.JsonKey());
- AutoModeEntry · class · L43-L46 — internal sealed record AutoModeEntry(int Index, string? Text, string RawJson)
- IsEditable · variable · L45-L45 — public bool IsEditable => this.Text is not null;
- AutoModeList · class · L49-L49 — internal sealed record AutoModeList(AutoModeListKind Kind, bool IncludesDefaults, IReadOnlyList<AutoModeEntry> Entries);
- AutoModeSettings · class · L51-L54 — internal sealed record AutoModeSettings(IReadOnlyList<AutoModeList> Lists, bool ClassifyAllShell)
- Get · method · L53-L53 — public AutoModeList Get(AutoModeListKind kind) => this.Lists.Single(l => l.Kind == kind);
- AutoModeSettingsParser · class · L57-L116 — internal static class AutoModeSettingsParser
- Parse · method · L60-L85 — public static AutoModeSettings Parse(JsonObject root)
- ParseList · method · L87-L115 — private static AutoModeList ParseList(JsonObject autoMode, AutoModeListKind kind)
