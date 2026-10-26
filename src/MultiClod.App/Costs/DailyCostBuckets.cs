namespace MultiClod.App.Costs;

/// <summary>
/// One log file's costs: the all-time per-model totals plus the same costs split by local calendar
/// day (the day each assistant line's timestamp falls on in this machine's timezone when the line
/// was first read).
/// </summary>
internal sealed record SessionFileCosts(
    IReadOnlyDictionary<string, decimal?> ModelCosts,
    IReadOnlyDictionary<DateOnly, Dictionary<string, decimal?>> Days)
{
    public static readonly SessionFileCosts Empty = new(new Dictionary<string, decimal?>(), new Dictionary<DateOnly, Dictionary<string, decimal?>>());
}

internal static class DailyCostBuckets
{
    public static DateOnly DayOf(DateTimeOffset timestamp) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(timestamp, TimeZoneInfo.Local).DateTime);

    public static void Accumulate(Dictionary<DateOnly, Dictionary<string, decimal?>> days, DateTimeOffset timestamp, string modelSlug, decimal? cost)
    {
        var key = DayOf(timestamp);
        if (!days.TryGetValue(key, out var day))
        {
            day = new Dictionary<string, decimal?>();
            days[key] = day;
        }

        StickyNullCostAccumulator.Accumulate(day, modelSlug, cost);
    }

    public static Dictionary<DateOnly, Dictionary<string, decimal?>> Copy(Dictionary<DateOnly, Dictionary<string, decimal?>> source) =>
        source.ToDictionary(kvp => kvp.Key, kvp => new Dictionary<string, decimal?>(kvp.Value));
}
