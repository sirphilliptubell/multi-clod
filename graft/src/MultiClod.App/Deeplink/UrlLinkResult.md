# src/MultiClod.App/Deeplink/UrlLinkResult.cs

- UrlLinkResult · class · L8-L8 — internal abstract record UrlLinkResult;
- OpenSessionLogLink · class · L10-L10 — internal sealed record OpenSessionLogLink(string Source) : UrlLinkResult;
- StartBatchLink · class · L12-L15 — internal sealed record StartBatchLink(string Source, string? ProjectName) : UrlLinkResult
- SourceKind · variable · L14-L14 — public UrlSourceKind SourceKind => UrlSourceKinds.Classify(this.Source);
- RejectedLink · class · L17-L17 — internal sealed record RejectedLink(string Reason, string? ExampleUrl) : UrlLinkResult;
- UrlSourceKind · enum · L20-L25 — internal enum UrlSourceKind
- UrlSourceKinds · class · L27-L54 — internal static class UrlSourceKinds
- Classify · method · L29-L45 — public static UrlSourceKind Classify(string source)
- DescribeWarning · method · L48-L53 — public static string? DescribeWarning(UrlSourceKind kind) => kind switch
