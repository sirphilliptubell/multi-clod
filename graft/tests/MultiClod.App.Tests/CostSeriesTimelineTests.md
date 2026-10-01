# tests/MultiClod.App.Tests/CostSeriesTimelineTests.cs

- CostSeriesTimelineTests · class · L10-L48 — public sealed class CostSeriesTimelineTests
- TryAppend_SameMessageIdOnConsecutiveLines_OnlyCountsCostOnce · method · L12-L29 — [Test]
- TryAppend_DifferentMessageIds_CountsEachOncePerTurn · method · L31-L40 — [Test]
- AssistantLine · method · L42-L45 — private static string AssistantLine(string model, long inputTokens, long outputTokens, string messageId) =>
- Parse · method · L47-L47 — private static ParsedLine Parse(string json) => TranscriptLineParser.Parse(json);
