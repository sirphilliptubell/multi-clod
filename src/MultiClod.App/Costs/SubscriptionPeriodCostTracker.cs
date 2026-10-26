namespace MultiClod.App.Costs;

/// <summary>One model family's share of a period total.</summary>
internal readonly record struct FamilyCost(string Family, decimal AmountUsd);

/// <summary>Period-to-date cost: the known total plus per-family amounts, highest first, zeros omitted.</summary>
internal sealed record PeriodCostSummary(decimal TotalUsd, IReadOnlyList<FamilyCost> Families);

/// <summary>
/// App-wide merge of every known log file's per-day costs, so "cost since a date" can be summed
/// without touching any transcript. SessionCostMonitorService (live tree sessions) and
/// ProjectCostScanner (every log under ~/.claude/projects) both feed it, keyed by file path so a
/// file reached by both is counted once; reads can come from any thread.
/// </summary>
internal sealed class SubscriptionPeriodCostTracker
{
    private readonly object gate = new();
    private readonly Dictionary<string, IReadOnlyDictionary<DateOnly, Dictionary<string, decimal?>>> daysByFile = new(StringComparer.OrdinalIgnoreCase);

    // Raised (on whatever thread changed the data) whenever the tracked days change, or when
    // NotifyChanged is called to make a listener re-evaluate time-dependent state (day rollover).
    public event Action? Changed;

    public void SetFile(string filePath, IReadOnlyDictionary<DateOnly, Dictionary<string, decimal?>> days)
    {
        lock (this.gate)
        {
            this.daysByFile[filePath] = days;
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
                removedAny |= this.daysByFile.Remove(path);
            }
        }

        if (removedAny)
        {
            this.Changed?.Invoke();
        }
    }

    public void NotifyChanged() => this.Changed?.Invoke();

    // Sums every day on or after periodStart (a local calendar date). Unpriced (null) amounts and families
    // that add up to zero are left out.
    public PeriodCostSummary Summarize(DateOnly periodStart)
    {
        var byFamily = new Dictionary<string, decimal>(StringComparer.Ordinal);

        lock (this.gate)
        {
            foreach (var fileDays in this.daysByFile.Values)
            {
                foreach (var (day, models) in fileDays)
                {
                    if (day < periodStart)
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
