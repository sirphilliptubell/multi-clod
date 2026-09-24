# src/MultiClod.App/Costs/ClaudeUsageReader.cs

- ClaudeUsageLine · class · L12-L12 — internal sealed record ClaudeUsageLine(string ModelSlug, ClaudeUsage Usage, DateTimeOffset? Timestamp);
- ClaudeUsageReader · class · L20-L64 — internal static class ClaudeUsageReader
- TryRead · method · L22-L58 — public static ClaudeUsageLine? TryRead(JsonElement lineRoot)
- GetLong · method · L60-L63 — private static long GetLong(JsonElement element, string propertyName) =>
