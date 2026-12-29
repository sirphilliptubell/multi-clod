using MultiClod.App.Costs;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class ProjectCostScannerTests
{
    [Test]
    public async Task ScanOnce_CountsEveryLogUnderRoot_IncludingSubagentLogs_AndDropsDeletedOnes()
    {
        var root = Path.Combine(Path.GetTempPath(), "mc-scan-" + Guid.NewGuid().ToString("N"));
        try
        {
            var main = Path.Combine(root, "proj-a", "s1.jsonl");
            var sub = Path.Combine(root, "proj-b", "s2", "subagents", "agent-x.jsonl");
            Directory.CreateDirectory(Path.GetDirectoryName(main)!);
            Directory.CreateDirectory(Path.GetDirectoryName(sub)!);
            var stamp = DateTimeOffset.UtcNow.ToString("o");
            var line = "{\"type\":\"assistant\",\"timestamp\":\"" + stamp + "\",\"message\":{\"model\":\"claude-opus-4-8\",\"usage\":{\"input_tokens\":1000000,\"output_tokens\":0}}}\n";
            File.WriteAllText(main, line);
            File.WriteAllText(sub, line);

            var tracker = new SubscriptionPeriodCostTracker();
            using var scanner = new ProjectCostScanner(tracker, root, Timeout.InfiniteTimeSpan);
            scanner.ScanOnce();
            var since = DateOnly.FromDateTime(DateTime.Now).AddDays(-1);

            await Assert.That(tracker.Summarize(since).TotalUsd).IsEqualTo(10m);

            File.Delete(sub);
            scanner.ScanOnce();

            await Assert.That(tracker.Summarize(since).TotalUsd).IsEqualTo(5m);
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    [Test]
    public async Task ScanOnce_UnchangedLogs_DoNotRaiseChangedAgain_ButGrownLogsDo()
    {
        var root = Path.Combine(Path.GetTempPath(), "mc-scan-" + Guid.NewGuid().ToString("N"));
        try
        {
            var log = Path.Combine(root, "proj-a", "s1.jsonl");
            Directory.CreateDirectory(Path.GetDirectoryName(log)!);
            var stamp = DateTimeOffset.UtcNow.ToString("o");
            var line = "{\"type\":\"assistant\",\"timestamp\":\"" + stamp + "\",\"message\":{\"model\":\"claude-opus-4-8\",\"usage\":{\"input_tokens\":1000000,\"output_tokens\":0}}}\n";
            File.WriteAllText(log, line);

            var tracker = new SubscriptionPeriodCostTracker();
            var changes = 0;
            tracker.Changed += () => changes++;
            using var scanner = new ProjectCostScanner(tracker, root, Timeout.InfiniteTimeSpan);

            scanner.ScanOnce();
            scanner.ScanOnce();
            scanner.ScanOnce();
            await Assert.That(changes).IsEqualTo(1);

            File.AppendAllText(log, line);
            scanner.ScanOnce();
            var since = DateOnly.FromDateTime(DateTime.Now).AddDays(-1);

            await Assert.That(changes).IsEqualTo(2);
            await Assert.That(tracker.Summarize(since).TotalUsd).IsEqualTo(10m);
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }
}
