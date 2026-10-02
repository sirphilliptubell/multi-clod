# src/MultiClod.App/Deeplink/UrlLinkRouter.cs

- UrlLinkRouter · class · L12-L171 — internal static class UrlLinkRouter
- Actions · variable · L17-L29 — public static IReadOnlyList<UrlLinkAction> Actions { get; } =
- Parse · method · L31-L49 — public static UrlLinkResult Parse(string rawUrl)
- ParseQuery · method · L51-L68 — private static List<KeyValuePair<string, string>> ParseQuery(string query)
- TryReadRequired · method · L73-L97 — private static bool TryReadRequired(
- ParseOpenSessionLog · method · L99-L107 — private static UrlLinkResult ParseOpenSessionLog(IReadOnlyList<KeyValuePair<string, string>> query, string example)
- ParseStartBatch · method · L109-L126 — private static UrlLinkResult ParseStartBatch(IReadOnlyList<KeyValuePair<string, string>> query, string example)
- TryNormalizeWorkbookSource · method · L132-L170 — private static bool TryNormalizeWorkbookSource(string raw, out string source, out string? error)
