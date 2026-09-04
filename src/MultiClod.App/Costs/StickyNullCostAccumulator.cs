namespace MultiClod.App.Costs;

/// <summary>
/// Sticky-null: once a model's cost has gone unknown, it stays unknown until the caller fully
/// re-derives the whole dictionary from scratch (SessionCostFileProcessor's self-heal path is the
/// only place that happens) - shared by SessionCostFileProcessor, SessionCostAggregator, and
/// CostSeriesTimeline, previously copy-pasted three times and kept in sync only by comments.
/// </summary>
internal static class StickyNullCostAccumulator
{
    public static void Accumulate(IDictionary<string, decimal?> costs, string modelSlug, decimal? cost)
    {
        if (costs.TryGetValue(modelSlug, out var existing) && existing is null)
        {
            return;
        }

        costs[modelSlug] = cost is null ? null : (existing ?? 0m) + cost.Value;
    }
}
