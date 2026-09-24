# tests/MultiClod.App.Tests/TreeGraphBuilderTests.cs

- TreeGraphBuilderTests · class · L8-L216 — public sealed class TreeGraphBuilderTests
- Build_ForegroundSpawn_ChildLinkedWithSpawnAndReturnBox · method · L10-L41 — [Test]
- Build_BackgroundSpawn_MainEntriesInterleaveBetweenSpawnAndReturn · method · L43-L66 — [Test]
- Build_SubagentMissingMetaJson_IsOrphanAtDepthOne · method · L68-L93 — [Test]
- Build_NestedSubagent_ResolvesDepthTwoFromParentChain · method · L95-L126 — [Test]
- Build_ChildStillRunning_HasSpawnBoxButNoReturnBox · method · L128-L150 — [Test]
- Build_ShowAllEventsFalse_SkipsSystemMetaRows · method · L152-L173 — [Test]
- ToolUseLine · method · L175-L176 — internal static string ToolUseLine(string toolUseId, string toolName) =>
- ToolResultLine · method · L178-L179 — internal static string ToolResultLine(string toolUseId, string content) =>
- UserTextLine · method · L181-L182 — internal static string UserTextLine(string text) =>
- AssistantTextLine · method · L184-L185 — internal static string AssistantTextLine(string text) =>
- WriteSubagent · method · L187-L197 — internal static void WriteSubagent(string sessionDir, string agentFileStem, string toolUseId, string? parentAgentId, int spawnDepth, string[] lines)
- CreateScratchDirectory · method · L199-L204 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L206-L215 — private static void DeleteScratchDirectory(string path)
