# src/MultiClod.App/Costs/ClaudeUsageReader.cs

- ClaudeUsageLine · class · L17-L17 — internal sealed record ClaudeUsageLine(string ModelSlug, ClaudeUsage Usage, DateTimeOffset? Timestamp, string MessageId);
- ClaudeUsageReader · class · L25-L73 — internal static class ClaudeUsageReader
- TryRead · method · L27-L67 — public static ClaudeUsageLine? TryRead(JsonElement lineRoot)
- GetLong · method · L69-L72 — private static long GetLong(JsonElement element, string propertyName) =>
