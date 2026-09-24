# src/MultiClod.App/Context/ContextTreeBuilder.cs

- ContextTreeBuilder · class · L16-L92 — internal static class ContextTreeBuilder
- BuildRoot · method · L23-L27 — public static ContextFileNodeViewModel BuildRoot(string? claudeMdPathOverride = null)
- BuildNode · method · L29-L57 — private static ContextFileNodeViewModel BuildNode(string resolvedPath, string? rawImportText, IReadOnlyList<string> ancestorPaths, int hop)
- BuildChild · method · L59-L76 — private static ContextFileNodeViewModel BuildChild(string containingDir, string token, IReadOnlyList<string> childAncestors, int childHop)
- ReadImportTokens · method · L78-L91 — private static IReadOnlyList<string> ReadImportTokens(string resolvedPath)
