namespace MultiClod.App.Costs;

/// <summary>
/// One log file's costs: the all-time per-model totals plus the same costs split into 15-minute
/// UTC buckets. 15 minutes because every real-world UTC offset is a multiple of 15, so a local
/// midnight period start always lands exactly on a bucket boundary.
/// </summary>
internal sealed record SessionFileCosts(
    IReadOnlyDictionary<string, decimal?> ModelCosts,
    IReadOnlyDictionary<DateTime, Dictionary<string, decimal?>> Buckets)
{
    public static readonly SessionFileCosts Empty = new(new Dictionary<string, decimal?>(), new Dictionary<DateTime, Dictionary<string, decimal?>>());
}

internal static class PeriodCostBuckets
{
    private static readonly TimeSpan BucketSize = TimeSpan.FromMinutes(15);

    public static DateTime BucketStartUtc(DateTimeOffset timestamp)
    {
        var utcTicks = timestamp.UtcDateTime.Ticks;
        return new DateTime(utcTicks - (utcTicks % BucketSize.Ticks), DateTimeKind.Utc);
    }

    public static void Accumulate(Dictionary<DateTime, Dictionary<string, decimal?>> buckets, DateTimeOffset timestamp, string modelSlug, decimal? cost)
    {
        var key = BucketStartUtc(timestamp);
        if (!buckets.TryGetValue(key, out var bucket))
        {
            bucket = new Dictionary<string, decimal?>();
            buckets[key] = bucket;
        }

        StickyNullCostAccumulator.Accumulate(bucket, modelSlug, cost);
    }

    public static Dictionary<DateTime, Dictionary<string, decimal?>> Copy(Dictionary<DateTime, Dictionary<string, decimal?>> source) =>
        source.ToDictionary(kvp => kvp.Key, kvp => new Dictionary<string, decimal?>(kvp.Value));
}
