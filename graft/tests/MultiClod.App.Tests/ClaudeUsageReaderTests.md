# tests/MultiClod.App.Tests/ClaudeUsageReaderTests.cs

- ClaudeUsageReaderTests · class · L9-L91 — public sealed class ClaudeUsageReaderTests
- TryRead_LineWithCacheCreationBreakdown_UsesBreakdown · method · L11-L32 — [Test]
- TryRead_LineWithoutCacheCreationBreakdown_TreatsAllAsFiveMinuteWrite · method · L34-L48 — [Test]
- TryRead_UserLineWithNoUsage_ReturnsNull · method · L50-L58 — [Test]
- TryRead_LineWithId_ReadsMessageId · method · L60-L73 — [Test]
- TryRead_LineWithoutId_MessageIdIsEmpty · method · L75-L88 — [Test]
- Parse · method · L90-L90 — private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement.Clone();
