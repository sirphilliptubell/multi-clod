# src/MultiClod.App/Costs/SessionCostFileProcessor.cs

- SessionCostFileProcessor · class · L13-L128 — internal static class SessionCostFileProcessor
- ProcessFile · method · L15-L82 — public static SessionCostFileResult ProcessFile(string jsonlPath)
- ReadAndAccumulate · method · L88-L104 — private static long ReadAndAccumulate(string jsonlPath, long startOffset, Dictionary<string, decimal?> costs, ref string? lastModelSlug)
- ProcessLine · method · L111-L127 — private static void ProcessLine(string rawLine, Dictionary<string, decimal?> costs, ref string? lastModelSlug)
- SessionCostFileResult · class · L135-L135 — internal readonly record struct SessionCostFileResult(IReadOnlyDictionary<string, decimal?> ModelCostsUsd, string? LastModelSlug);
