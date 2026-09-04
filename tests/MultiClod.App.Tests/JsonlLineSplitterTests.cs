using System.Text;
using MultiClod.App.SessionLog.Parsing;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class JsonlLineSplitterTests
{
    [Test]
    public async Task ExtractCompleteLines_EmptyInput_ReturnsNoLinesAndConsumesNothing()
    {
        var result = JsonlLineSplitter.ExtractCompleteLines(ReadOnlySpan<byte>.Empty);

        await Assert.That(result.Lines).IsEmpty();
        await Assert.That(result.ConsumedBytes).IsEqualTo(0);
    }

    [Test]
    public async Task ExtractCompleteLines_NoTrailingNewline_LeavesTornLineUnconsumed()
    {
        var bytes = Encoding.UTF8.GetBytes("complete\npartial");

        var result = JsonlLineSplitter.ExtractCompleteLines(bytes);

        await Assert.That(result.Lines).IsEquivalentTo(["complete"]);
        await Assert.That(result.ConsumedBytes).IsEqualTo("complete\n".Length);
    }

    [Test]
    public async Task ExtractCompleteLines_CrLfLineEndings_TrimsTrailingCr()
    {
        var bytes = Encoding.UTF8.GetBytes("one\r\ntwo\r\n");

        var result = JsonlLineSplitter.ExtractCompleteLines(bytes);

        await Assert.That(result.Lines).IsEquivalentTo(["one", "two"]);
        await Assert.That(result.ConsumedBytes).IsEqualTo(bytes.Length);
    }

    [Test]
    public async Task ExtractCompleteLines_BlankLines_AreSkippedButStillConsumed()
    {
        var bytes = Encoding.UTF8.GetBytes("one\n\ntwo\n");

        var result = JsonlLineSplitter.ExtractCompleteLines(bytes);

        await Assert.That(result.Lines).IsEquivalentTo(["one", "two"]);
        await Assert.That(result.ConsumedBytes).IsEqualTo(bytes.Length);
    }
}
