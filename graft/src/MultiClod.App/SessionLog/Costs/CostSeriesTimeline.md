# src/MultiClod.App/SessionLog/Costs/CostSeriesTimeline.cs

- CostSeriesTimeline · class · L18-L88 — internal sealed class CostSeriesTimeline
- CostSeriesTimeline · method · L27-L31 — public CostSeriesTimeline(string agentId, string filePath)
- CostByModel · variable · L33-L33 — public IReadOnlyDictionary<string, decimal?> CostByModel => this.costByModel;
- EffectivePoints · method · L38-L39 — public IReadOnlyList<CostTimelinePoint> EffectivePoints() =>
- TryAppend · method · L41-L83 — public CostTimelinePoint? TryAppend(ParsedLine parsed, bool includeAllLines)
- ComputeBucketKey · method · L86-L87 — private static long ComputeBucketKey(DateTimeOffset timestamp) =>
