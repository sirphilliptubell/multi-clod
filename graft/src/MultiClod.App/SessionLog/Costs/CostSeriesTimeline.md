# src/MultiClod.App/SessionLog/Costs/CostSeriesTimeline.cs

- CostSeriesTimeline · class · L18-L98 — internal sealed class CostSeriesTimeline
- CostSeriesTimeline · method · L28-L32 — public CostSeriesTimeline(string agentId, string filePath)
- CostByModel · variable · L34-L34 — public IReadOnlyDictionary<string, decimal?> CostByModel => this.costByModel;
- EffectivePoints · method · L39-L40 — public IReadOnlyList<CostTimelinePoint> EffectivePoints() =>
- TryAppend · method · L42-L93 — public CostTimelinePoint? TryAppend(ParsedLine parsed, bool includeAllLines)
- ComputeBucketKey · method · L96-L97 — private static long ComputeBucketKey(DateTimeOffset timestamp) =>
