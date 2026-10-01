# src/MultiClod.App/Costs/SessionCostFileProcessor.cs

- SessionCostFileProcessor · class · L13-L144 — internal static class SessionCostFileProcessor
- ProcessFile · method · L15-L89 — public static SessionCostFileResult ProcessFile(string jsonlPath)
- ReadAndAccumulate · method · L95-L111 — private static long ReadAndAccumulate(string jsonlPath, long startOffset, Dictionary<string, decimal?> costs, ref string? lastModelSlug, HashSet<string> seenMessageIds)
- ProcessLine · method · L118-L143 — private static void ProcessLine(string rawLine, Dictionary<string, decimal?> costs, ref string? lastModelSlug, HashSet<string> seenMessageIds)
- SessionCostFileResult · class · L151-L151 — internal readonly record struct SessionCostFileResult(IReadOnlyDictionary<string, decimal?> ModelCostsUsd, string? LastModelSlug);
