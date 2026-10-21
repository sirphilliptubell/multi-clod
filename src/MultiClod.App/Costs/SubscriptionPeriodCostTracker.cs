namespace MultiClod.App.Costs;

/// <summary>One model family's share of a period total.</summary>
internal readonly record struct FamilyCost(string Family, decimal AmountUsd);

/// <summary>Period-to-date cost: the known total plus per-family amounts, highest first, zeros omitted.</summary>
internal sealed record PeriodCostSummary(decimal TotalUsd, IReadOnlyList<FamilyCost> Families);

/// <summary>
/// App-wide merge of every watched log file's 15-minute cost buckets, so "cost since a date" can be
/// summed without touching any transcript. SessionCostMonitorService feeds it from its drain thread
/// and clears a file's entry when its session goes away; reads can come from any thread.
/// </summary>
internal sealed class SubscriptionPeriodCostTracker
{
    private readonly object gate = new();
    private readonly Dictionary<string, IReadOnlyDictionary<DateTime, Dictionary<string, decimal?>>> bucketsByFile = new(StringComparer.OrdinalIgnoreCase);

    // Raised (on whatever thread changed the data) whenever the tracked buckets change, or when
    // NotifyChanged is called to make a listener re-evaluate time-dependent state (day rollover).
    public event Action? Changed;

    public void SetFile(string filePath, IReadOnlyDictionary<DateTime, Dictionary<string, decimal?>> buckets)
    {
        lock (this.gate)
        {
            this.bucketsByFile[filePath] = buckets;
        }

        this.Changed?.Invoke();
    }

    public void RemoveFiles(IEnumerable<string> filePaths)
    {
        var removedAny = false;
        lock (this.gate)
        {
            foreach (var path in filePaths)
            {
                removedAny |= this.bucketsByFile.Remove(path);
            }
        }

        if (removedAny)
        {
            this.Changed?.Invoke();
        }
    }

    public void NotifyChanged() => this.Changed?.Invoke();

    // Sums every bucket starting at or after periodStartUtc. Unpriced (null) amounts and families
    // that add up to zero are left out.
    public PeriodCostSummary Summarize(DateTime periodStartUtc)
    {
        var byFamily = new Dictionary<string, decimal>(StringComparer.Ordinal);

        lock (this.gate)
        {
            foreach (var fileBuckets in this.bucketsByFile.Values)
            {
                foreach (var (bucketStart, models) in fileBuckets)
                {
                    if (bucketStart < periodStartUtc)
                    {
                        continue;
                    }

                    foreach (var (slug, cost) in models)
                    {
                        if (cost is { } amount)
                        {
                            var family = ModelFamily.FromSlug(slug);
                            byFamily[family] = byFamily.GetValueOrDefault(family) + amount;
                        }
                    }
                }
            }
        }

        var families = byFamily
            .Where(kvp => kvp.Value > 0m)
            .OrderByDescending(kvp => kvp.Value)
            .ThenBy(kvp => kvp.Key, StringComparer.Ordinal)
            .Select(kvp => new FamilyCost(kvp.Key, kvp.Value))
            .ToList();

        return new PeriodCostSummary(families.Sum(f => f.AmountUsd), families);
    }
}
