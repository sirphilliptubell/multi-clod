# src/MultiClod.App/Costs/SessionCostSummary.cs

- ModelCostEntry · class · L7-L7 — internal readonly record struct ModelCostEntry(string ModelSlug, decimal? AmountUsd);
- SessionCostSummary · struct · L14-L40 — internal readonly struct SessionCostSummary
- SessionCostSummary · method · L20-L26 — private SessionCostSummary(bool hasAnyData, decimal knownTotalUsd, bool hasUnknownContribution, IReadOnlyList<ModelCostEntry> modelBreakdown)
- HasAnyData · variable · L28-L28 — public bool HasAnyData { get; }
- KnownTotalUsd · variable · L30-L30 — public decimal KnownTotalUsd { get; }
- HasUnknownContribution · variable · L32-L32 — public bool HasUnknownContribution { get; }
- ModelBreakdown · variable · L36-L36 — public IReadOnlyList<ModelCostEntry> ModelBreakdown { get; }
- Of · method · L38-L39 — public static SessionCostSummary Of(decimal knownTotalUsd, bool hasUnknownContribution, IReadOnlyList<ModelCostEntry> modelBreakdown) =>
