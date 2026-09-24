# tests/MultiClod.App.Tests/AgentMetaReaderTests.cs

- AgentMetaReaderTests · class · L8-L132 — public sealed class AgentMetaReaderTests
- TryRead_ValidMetaJson_ReturnsPopulatedAgentMeta · method · L10-L36 — [Test]
- TryRead_MissingFile_ReturnsNull · method · L38-L52 — [Test]
- TryRead_MalformedJson_ReturnsNull · method · L54-L71 — [Test]
- TryRead_MissingToolUseId_ReturnsNull · method · L75-L92 — [Test]
- TryRead_MissingParentAgentIdAndSpawnDepth_DefaultsToDepthOneNullParent · method · L94-L113 — [Test]
- CreateScratchDirectory · method · L115-L120 — private static string CreateScratchDirectory()
- DeleteScratchDirectory · method · L122-L131 — private static void DeleteScratchDirectory(string path)
