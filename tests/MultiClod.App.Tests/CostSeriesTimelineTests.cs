using System.Text.Json;
using MultiClod.App.SessionLog.Costs;
using MultiClod.App.SessionLog.Parsing;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class CostSeriesTimelineTests
{
    [Test]
    public async Task TryAppend_SameMessageIdOnConsecutiveLines_OnlyCountsCostOnce()
    {
        // Mirrors what Claude Code actually writes for one API turn with several content blocks
        // (e.g. text + tool_use): multiple consecutive JSONL lines that each repeat the same
        // message.id and the same full message.usage.
        var series = new CostSeriesTimeline("main", "abc.jsonl");
        var line = AssistantLine("claude-opus-4-8", 1_000_000, 1_000_000, "msg_same"); // $30 if priced once

        series.TryAppend(Parse(line), includeAllLines: false);
        var second = series.TryAppend(Parse(line), includeAllLines: false);
        var third = series.TryAppend(Parse(line), includeAllLines: false);

        await Assert.That(second!.CumulativeUsd).IsEqualTo(30m);
        await Assert.That(third!.CumulativeUsd).IsEqualTo(30m);
        await Assert.That(third.DeltaUsd).IsEqualTo(0m);
        await Assert.That(series.CostByModel["claude-opus-4-8"]).IsEqualTo(30m);
    }

    [Test]
    public async Task TryAppend_DifferentMessageIds_CountsEachOncePerTurn()
    {
        var series = new CostSeriesTimeline("main", "abc.jsonl");

        series.TryAppend(Parse(AssistantLine("claude-opus-4-8", 1_000_000, 1_000_000, "msg_a")), includeAllLines: false); // $30
        var last = series.TryAppend(Parse(AssistantLine("claude-opus-4-8", 1_000_000, 1_000_000, "msg_b")), includeAllLines: false); // $30

        await Assert.That(last!.CumulativeUsd).IsEqualTo(60m);
    }

    private static string AssistantLine(string model, long inputTokens, long outputTokens, string messageId) =>
        "{\"type\":\"assistant\",\"timestamp\":\"2026-07-16T20:53:27.143Z\",\"message\":{\"id\":\""
        + messageId + "\",\"model\":\"" + model + "\",\"usage\":{\"input_tokens\":" + inputTokens
        + ",\"output_tokens\":" + outputTokens + ",\"cache_read_input_tokens\":0,\"cache_creation_input_tokens\":0}}}";

    private static ParsedLine Parse(string json) => TranscriptLineParser.Parse(json);
}
