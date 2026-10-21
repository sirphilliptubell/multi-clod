using System.Globalization;

namespace MultiClod.App.Costs;

/// <summary>
/// Builds the top status strip's text ("Since Oct 14 · Total $145.79 · Opus $123.45 · Sonnet $22.34").
/// `nowLocal` is passed in rather than read, so period rollover is testable without a clock.
/// </summary>
internal static class SubscriptionPeriodStrip
{
    public static string Build(SubscriptionPeriodCostTracker tracker, int startDay, DateTime nowLocal, IFormatProvider? culture = null)
    {
        var startDate = SubscriptionPeriod.StartFor(DateOnly.FromDateTime(nowLocal), startDay);
        var periodStartUtc = DateTime.SpecifyKind(startDate.ToDateTime(TimeOnly.MinValue), DateTimeKind.Local).ToUniversalTime();

        return Format(startDate, tracker.Summarize(periodStartUtc), culture);
    }

    public static string Format(DateOnly periodStart, PeriodCostSummary summary, IFormatProvider? culture = null)
    {
        var parts = new List<string>
        {
            "Since " + periodStart.ToString("MMM d", culture ?? CultureInfo.CurrentCulture),
            "Total " + CostFormatting.FormatKnownAmount(summary.TotalUsd),
        };

        parts.AddRange(summary.Families.Select(f => $"{f.Family} {CostFormatting.FormatKnownAmount(f.AmountUsd)}"));
        return string.Join(" · ", parts);
    }
}
