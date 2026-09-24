# tests/MultiClod.App.Tests/ImportZipClassifierTests.cs

- ImportZipClassifierTests · class · L8-L151 — public sealed class ImportZipClassifierTests
- ClassifyAsync_MainSessionWithSubagent_ClassifiesBoth · method · L10-L35 — [Test]
- ClassifyAsync_OrphanSubagentsFolderWithNoSiblingJsonl_GoesToOtherFiles · method · L37-L57 — [Test]
- ClassifyAsync_NonGuidNamedJsonl_GoesToOtherFiles · method · L59-L76 — [Test]
- ClassifyAsync_OnlyUnrelatedFiles_HasContentTrueWithNoSessions · method · L78-L96 — [Test]
- ClassifyAsync_EmptyDirectory_HasContentFalse · method · L98-L112 — [Test]
- WriteMainSession · method · L114-L122 — private static void WriteMainSession(string root, Guid sessionId, string cwd, string aiTitle)
- WriteSubagent · method · L124-L132 — private static string WriteSubagent(string root, Guid sessionId, string agentFileStem, string content)
- CreateScratchDirectory · method · L134-L139 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L141-L150 — private static void DeleteScratchDirectory(string path)
