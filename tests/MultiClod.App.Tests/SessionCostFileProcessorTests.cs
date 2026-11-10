using MultiClod.App.Costs;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class SessionCostFileProcessorTests
{
    [Test]
    public async Task ProcessFile_FileDoesNotExist_ReturnsEmpty()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var result = SessionCostFileProcessor.ProcessFile(Path.Combine(scratchDir, "nope.jsonl"));

            await Assert.That(result).IsEmpty();
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task ProcessFile_NewFile_ComputesCostAndWritesSidecar()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var jsonlPath = Path.Combine(scratchDir, "abc.jsonl");
            File.WriteAllText(jsonlPath, AssistantLine("claude-opus-4-8", inputTokens: 1_000_000, outputTokens: 1_000_000) + "\n");

            var result = SessionCostFileProcessor.ProcessFile(jsonlPath);

            await Assert.That(result.ContainsKey("claude-opus-4-8")).IsTrue();
            await Assert.That(result["claude-opus-4-8"]).IsEqualTo(5m + 25m);

            var sidecarPath = Path.Combine(scratchDir, "abc.mc.json");
            await Assert.That(File.Exists(sidecarPath)).IsTrue();
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task ProcessFile_UnchangedMtime_TrustsSidecarWithoutReparsing()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var jsonlPath = Path.Combine(scratchDir, "abc.jsonl");
            File.WriteAllText(jsonlPath, AssistantLine("claude-opus-4-8", 100, 100) + "\n");
            var actualMtime = File.GetLastWriteTimeUtc(jsonlPath);

            // A sidecar claiming the file was already fully read, with a cost value that could not
            // possibly have come from the real 100/100-token line above - if ProcessFile trusts the
            // mtime match and skips reparsing, this bogus value comes back unchanged.
            var sidecarPath = SessionCostCacheFile.SidecarPathFor(jsonlPath);
            SessionCostCacheFile.Save(sidecarPath, new SessionCostCacheFile
            {
                LastReadOffset = new FileInfo(jsonlPath).Length,
                SourceLastWriteUtc = actualMtime,
                ModelCostsUsd = new Dictionary<string, decimal?> { ["claude-opus-4-8"] = 999.99m },
                DailyCostsUsd = new Dictionary<DateOnly, Dictionary<string, decimal?>>(),
            });

            var result = SessionCostFileProcessor.ProcessFile(jsonlPath);

            await Assert.That(result["claude-opus-4-8"]).IsEqualTo(999.99m);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task ProcessFile_AppendedLine_IncrementallyAddsToExistingTotal()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var jsonlPath = Path.Combine(scratchDir, "abc.jsonl");
            File.WriteAllText(jsonlPath, AssistantLine("claude-opus-4-8", 1_000_000, 0) + "\n"); // $5

            var first = SessionCostFileProcessor.ProcessFile(jsonlPath);
            await Assert.That(first["claude-opus-4-8"]).IsEqualTo(5m);

            File.AppendAllText(jsonlPath, AssistantLine("claude-opus-4-8", 1_000_000, 0) + "\n"); // another $5
            BumpMtime(jsonlPath);

            var second = SessionCostFileProcessor.ProcessFile(jsonlPath);
            await Assert.That(second["claude-opus-4-8"]).IsEqualTo(10m);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task ProcessFile_FileReplacedShorter_FullyReparsesFromScratch()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var jsonlPath = Path.Combine(scratchDir, "abc.jsonl");
            File.WriteAllText(jsonlPath, AssistantLine("claude-opus-4-8", 1_000_000, 0) + "\n" + AssistantLine("claude-opus-4-8", 1_000_000, 0) + "\n");
            var first = SessionCostFileProcessor.ProcessFile(jsonlPath);
            await Assert.That(first["claude-opus-4-8"]).IsEqualTo(10m);

            // Simulate Claude Code replacing the transcript file (e.g. /clear) with a shorter one.
            File.WriteAllText(jsonlPath, AssistantLine("claude-haiku-4-5", 1_000_000, 0) + "\n"); // $1

            var second = SessionCostFileProcessor.ProcessFile(jsonlPath);

            await Assert.That(second.ContainsKey("claude-opus-4-8")).IsFalse();
            await Assert.That(second["claude-haiku-4-5"]).IsEqualTo(1m);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task ProcessFile_TrulyUnknownModel_RecordsNullCost()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var jsonlPath = Path.Combine(scratchDir, "abc.jsonl");
            File.WriteAllText(jsonlPath, AssistantLine("definitely-not-a-real-model", 100, 100) + "\n");

            var result = SessionCostFileProcessor.ProcessFile(jsonlPath);

            await Assert.That(result.ContainsKey("definitely-not-a-real-model")).IsTrue();
            await Assert.That(result["definitely-not-a-real-model"]).IsNull();
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task ProcessFile_PreviouslyUnknownModelNowKnown_SelfHealsWithFullReparse()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var jsonlPath = Path.Combine(scratchDir, "abc.jsonl");
            File.WriteAllText(jsonlPath, AssistantLine("claude-opus-4-8", 1_000_000, 1_000_000) + "\n"); // $30 if priced
            var actualMtime = File.GetLastWriteTimeUtc(jsonlPath);

            // Sidecar claims this file was already fully read, with "claude-opus-4-8" recorded as
            // unknown/null at the time - even though it's actually a known model (and mtime still
            // matches, which would normally short-circuit to "nothing changed").
            var sidecarPath = SessionCostCacheFile.SidecarPathFor(jsonlPath);
            SessionCostCacheFile.Save(sidecarPath, new SessionCostCacheFile
            {
                LastReadOffset = new FileInfo(jsonlPath).Length,
                SourceLastWriteUtc = actualMtime,
                ModelCostsUsd = new Dictionary<string, decimal?> { ["claude-opus-4-8"] = null },
            });

            var result = SessionCostFileProcessor.ProcessFile(jsonlPath);

            await Assert.That(result["claude-opus-4-8"]).IsEqualTo(30m);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task ProcessFileWithDays_SplitsCostsByLocalDay()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var jsonlPath = Path.Combine(scratchDir, "abc.jsonl");
            File.WriteAllText(
                jsonlPath,
                AssistantLine("claude-opus-4-8", 1_000_000, 0, LocalStamp(2026, 7, 16, 1)) + "\n" // $5
                + AssistantLine("claude-opus-4-8", 1_000_000, 0, LocalStamp(2026, 7, 16, 23)) + "\n" // $5, same local day
                + AssistantLine("claude-opus-4-8", 1_000_000, 0, LocalStamp(2026, 7, 17, 1)) + "\n"); // $5, next local day

            var result = SessionCostFileProcessor.ProcessFileWithDays(jsonlPath);

            await Assert.That(result.Days.Count).IsEqualTo(2);
            await Assert.That(result.Days[new DateOnly(2026, 7, 16)]["claude-opus-4-8"]).IsEqualTo(10m);
            await Assert.That(result.Days[new DateOnly(2026, 7, 17)]["claude-opus-4-8"]).IsEqualTo(5m);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task ProcessFileWithDays_LineWithoutTimestamp_SkipsDaysButNotAllTimeTotal()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var jsonlPath = Path.Combine(scratchDir, "abc.jsonl");
            File.WriteAllText(
                jsonlPath,
                "{\"type\":\"assistant\",\"message\":{\"model\":\"claude-opus-4-8\",\"usage\":{\"input_tokens\":100,\"output_tokens\":0}}}\n");

            var result = SessionCostFileProcessor.ProcessFileWithDays(jsonlPath);

            await Assert.That(result.ModelCosts.ContainsKey("claude-opus-4-8")).IsTrue();
            await Assert.That(result.Days).IsEmpty();
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task ProcessFileWithDays_AppendedLine_AddsToExistingDay()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var jsonlPath = Path.Combine(scratchDir, "abc.jsonl");
            File.WriteAllText(jsonlPath, AssistantLine("claude-opus-4-8", 1_000_000, 0) + "\n");
            SessionCostFileProcessor.ProcessFileWithDays(jsonlPath);

            File.AppendAllText(jsonlPath, AssistantLine("claude-opus-4-8", 1_000_000, 0) + "\n");
            BumpMtime(jsonlPath);
            var result = SessionCostFileProcessor.ProcessFileWithDays(jsonlPath);

            await Assert.That(result.Days.Count).IsEqualTo(1);
            await Assert.That(result.Days.Values.Single()["claude-opus-4-8"]).IsEqualTo(10m);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task ProcessFileWithDays_LegacySidecarWithoutDays_ReparsesToBackfill()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var jsonlPath = Path.Combine(scratchDir, "abc.jsonl");
            File.WriteAllText(jsonlPath, AssistantLine("claude-opus-4-8", 1_000_000, 0) + "\n"); // $5
            SessionCostCacheFile.Save(SessionCostCacheFile.SidecarPathFor(jsonlPath), new SessionCostCacheFile
            {
                LastReadOffset = new FileInfo(jsonlPath).Length,
                SourceLastWriteUtc = File.GetLastWriteTimeUtc(jsonlPath),
                ModelCostsUsd = new Dictionary<string, decimal?> { ["claude-opus-4-8"] = 5m },
            });

            var result = SessionCostFileProcessor.ProcessFileWithDays(jsonlPath);

            await Assert.That(result.ModelCosts["claude-opus-4-8"]).IsEqualTo(5m);
            await Assert.That(result.Days.Values.Single()["claude-opus-4-8"]).IsEqualTo(5m);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    private static string AssistantLine(string model, long inputTokens, long outputTokens, string timestamp = "2026-07-16T20:53:27.143Z") =>
        "{\"type\":\"assistant\",\"timestamp\":\"" + timestamp + "\",\"message\":{\"model\":\""
        + model + "\",\"usage\":{\"input_tokens\":" + inputTokens + ",\"output_tokens\":" + outputTokens
        + ",\"cache_read_input_tokens\":0,\"cache_creation_input_tokens\":0}}}";

    // ProcessFile skips reparsing when the file's mtime matches the cached one, and a write
    // immediately followed by an append can land in the same filesystem timestamp tick (seen on
    // CI) - so tests that append and re-read must move the mtime forward explicitly.
    private static void BumpMtime(string path) =>
        File.SetLastWriteTimeUtc(path, File.GetLastWriteTimeUtc(path).AddSeconds(2));

    private static string CreateScratchDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(path);
        return path;
    }

    private static void DeleteScratchDirectory(string path)
    {
        try
        {
            Directory.Delete(path, recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }

    private static string LocalStamp(int year, int month, int day, int hour) =>
        new DateTimeOffset(new DateTime(year, month, day, hour, 0, 0, DateTimeKind.Local)).UtcDateTime.ToString("o");
}
