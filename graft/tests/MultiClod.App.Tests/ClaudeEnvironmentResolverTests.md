# tests/MultiClod.App.Tests/ClaudeEnvironmentResolverTests.cs

- ClaudeEnvironmentResolverTests · class · L9-L156 — public sealed class ClaudeEnvironmentResolverTests
- Resolve_ProjectSettingsEnv_IsIncludedWithProjectSettingsSource · method · L11-L29 — [Test]
- Resolve_ProjectLocalOverridesProjectSettings · method · L31-L50 — [Test]
- Resolve_ProjectSettingsOverridesUserSettings · method · L52-L71 — [Test]
- Resolve_NonPrefixedNameInSettingsEnv_IsStillIncluded · method · L76-L92 — [Test]
- Resolve_MalformedProjectSettingsFile_IsTreatedAsAbsent · method · L94-L113 — [Test]
- Resolve_NoSettingsFilesPresent_ReportsNothingFromThem · method · L115-L129 — [Test]
- CreateScratchLayout · method · L131-L138 — private static (string Root, string WorkingDirectory, string UserSettingsPath) CreateScratchLayout()
- WriteSettings · method · L140-L144 — private static void WriteSettings(string path, object envValues)
- DeleteScratchDirectory · method · L146-L155 — private static void DeleteScratchDirectory(string path)
