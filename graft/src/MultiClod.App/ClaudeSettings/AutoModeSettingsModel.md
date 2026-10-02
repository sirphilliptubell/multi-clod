# src/MultiClod.App/ClaudeSettings/AutoModeSettingsModel.cs

- AutoModeState · class · L12-L15 — internal sealed record AutoModeState(AutoModeSettings? Settings, string? Error)
- IsEditable · variable · L14-L14 — public bool IsEditable => this.Settings is not null;
- AutoModeSettingsModel · class · L24-L150 — internal sealed class AutoModeSettingsModel
- AutoModeSettingsModel · method · L30-L33 — public AutoModeSettingsModel(ClaudeSettingsFile file)
- FilePath · variable · L35-L35 — public string FilePath => this.file.Path;
- Load · method · L37-L51 — public AutoModeState Load()
- AddEntry · method · L53-L68 — public AutoModeState AddEntry(AutoModeListKind kind, string text)
- EditEntry · method · L72-L92 — public AutoModeState EditEntry(AutoModeListKind kind, int index, string expectedText, string newText)
- RemoveEntry · method · L94-L97 — public AutoModeState RemoveEntry(AutoModeListKind kind, string text)
- SetIncludeDefaults · method · L99-L104 — public AutoModeState SetIncludeDefaults(AutoModeListKind kind, bool include)
- SetClassifyAllShell · method · L107-L112 — public AutoModeState SetClassifyAllShell(bool value)
- Describe · method · L115-L116 — private string Describe(SettingsFormatException ex) =>
- WithError · method · L119-L120 — private AutoModeState WithError(AutoModeState state, string error) =>
- IsString · method · L122-L123 — private static bool IsString(JsonNode? node, string text) =>
- Run · method · L125-L149 — private AutoModeState Run(Func<JsonObject, bool> edit)
