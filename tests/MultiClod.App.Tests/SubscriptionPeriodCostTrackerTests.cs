using System.Globalization;
using MultiClod.App.Costs;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class SubscriptionPeriodCostTrackerTests
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    [Test]
    public async Task Summarize_DifferentVersionsOfOneFamily_AreMerged()
    {
        var tracker = new SubscriptionPeriodCostTracker();
        tracker.SetFile("a.jsonl", Buckets((Utc(2026, 10, 15), "claude-opus-4-8", 10m)));
        tracker.SetFile("b.jsonl", Buckets((Utc(2026, 10, 16), "claude-opus-4-5", 5m)));

        var summary = tracker.Summarize(Utc(2026, 10, 14));

        await Assert.That(summary.Families.Count).IsEqualTo(1);
        await Assert.That(summary.Families[0].Family).IsEqualTo("Opus");
        await Assert.That(summary.Families[0].AmountUsd).IsEqualTo(15m);
        await Assert.That(summary.TotalUsd).IsEqualTo(15m);
    }

    [Test]
    public async Task Summarize_OrdersHighestFirstAndOmitsZeroAndUnpriced()
    {
        var tracker = new SubscriptionPeriodCostTracker();
        tracker.SetFile(
            "a.jsonl",
            Buckets(
                (Utc(2026, 10, 15), "claude-opus-4-8", 20m),
                (Utc(2026, 10, 15), "claude-sonnet-5", 50m),
                (Utc(2026, 10, 15), "claude-haiku-4-5", 0m),
                (Utc(2026, 10, 15), "claude-fable-5", null)));

        var summary = tracker.Summarize(Utc(2026, 10, 14));

        await Assert.That(summary.Families.Select(f => f.Family).ToArray()).IsEquivalentTo(new[] { "Sonnet", "Opus" });
        await Assert.That(summary.Families[0].Family).IsEqualTo("Sonnet");
        await Assert.That(summary.TotalUsd).IsEqualTo(70m);
    }

    [Test]
    public async Task Summarize_IgnoresBucketsBeforePeriodStart()
    {
        var tracker = new SubscriptionPeriodCostTracker();
        tracker.SetFile(
            "a.jsonl",
            Buckets(
                (Utc(2026, 10, 13), "claude-opus-4-8", 40m),
                (Utc(2026, 10, 15), "claude-opus-4-8", 3m)));

        await Assert.That(tracker.Summarize(Utc(2026, 10, 14)).TotalUsd).IsEqualTo(3m);
    }

    [Test]
    public async Task RemoveFiles_DropsTheirContribution()
    {
        var tracker = new SubscriptionPeriodCostTracker();
        tracker.SetFile("a.jsonl", Buckets((Utc(2026, 10, 15), "claude-opus-4-8", 10m)));
        tracker.SetFile("b.jsonl", Buckets((Utc(2026, 10, 15), "claude-opus-4-8", 5m)));

        tracker.RemoveFiles(["a.jsonl"]);

        await Assert.That(tracker.Summarize(Utc(2026, 10, 14)).TotalUsd).IsEqualTo(5m);
    }

    [Test]
    public async Task Format_EmptyPeriod_ShowsStartAndZeroTotal()
    {
        var text = SubscriptionPeriodStrip.Format(new DateOnly(2026, 10, 14), new PeriodCostSummary(0m, []), Culture);

        await Assert.That(text).IsEqualTo("Since Oct 14 · Total $0.00");
    }

    [Test]
    public async Task Format_ShowsTotalAndFamilies()
    {
        var summary = new PeriodCostSummary(145.79m, [new FamilyCost("Opus", 123.45m), new FamilyCost("Sonnet", 22.34m)]);

        var text = SubscriptionPeriodStrip.Format(new DateOnly(2026, 10, 14), summary, Culture);

        await Assert.That(text).IsEqualTo("Since Oct 14 · Total $145.79 · Opus $123.45 · Sonnet $22.34");
    }

    [Test]
    public async Task Format_TinyAmount_UsesLessThanCentFloor()
    {
        var summary = new PeriodCostSummary(0.004m, [new FamilyCost("Haiku", 0.004m)]);

        var text = SubscriptionPeriodStrip.Format(new DateOnly(2026, 10, 14), summary, Culture);

        await Assert.That(text).IsEqualTo("Since Oct 14 · Total <$0.01 · Haiku <$0.01");
    }

    [Test]
    public async Task Build_CrossingTheStartDay_ResetsToOnlyNewUsage()
    {
        var tracker = new SubscriptionPeriodCostTracker();
        tracker.SetFile(
            "a.jsonl",
            Buckets(
                (LocalToUtc(2026, 10, 20, 12), "claude-opus-4-8", 100m),
                (LocalToUtc(2026, 11, 14, 9), "claude-opus-4-8", 1m)));

        var before = SubscriptionPeriodStrip.Build(tracker, 14, new DateTime(2026, 11, 13, 23, 59, 0, DateTimeKind.Local), Culture);
        var after = SubscriptionPeriodStrip.Build(tracker, 14, new DateTime(2026, 11, 14, 10, 0, 0, DateTimeKind.Local), Culture);

        await Assert.That(before).IsEqualTo("Since Oct 14 · Total $101.00 · Opus $101.00");
        await Assert.That(after).IsEqualTo("Since Nov 14 · Total $1.00 · Opus $1.00");
    }

    private static DateTime Utc(int year, int month, int day) => new(year, month, day, 12, 0, 0, DateTimeKind.Utc);

    private static DateTime LocalToUtc(int year, int month, int day, int hour) =>
        new DateTime(year, month, day, hour, 0, 0, DateTimeKind.Local).ToUniversalTime();

    private static Dictionary<DateTime, Dictionary<string, decimal?>> Buckets(params (DateTime Start, string Slug, decimal? Cost)[] entries)
    {
        var buckets = new Dictionary<DateTime, Dictionary<string, decimal?>>();
        foreach (var (start, slug, cost) in entries)
        {
            if (!buckets.TryGetValue(start, out var bucket))
            {
                bucket = new Dictionary<string, decimal?>();
                buckets[start] = bucket;
            }

            bucket[slug] = cost;
        }

        return buckets;
    }
}
