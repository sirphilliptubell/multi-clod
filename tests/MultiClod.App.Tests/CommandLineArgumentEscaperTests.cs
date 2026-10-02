using MultiClod.App.BatchStart;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

/// <summary>
/// Expected values here were empirically verified against real cmd.exe/CRT argv parsing (via a
/// throwaway argv-echoing helper launched through `cmd.exe /c`), not derived from general cmd.exe
/// folklore - see CommandLineArgumentEscaper's own remarks for what was confirmed and why.
/// </summary>
public sealed class CommandLineArgumentEscaperTests
{
    [Test]
    public async Task PlainText_IsJustWrappedInQuotes()
    {
        await Assert.That(CommandLineArgumentEscaper.ToCmdSafeArgument("simple text")).IsEqualTo("\"simple text\"");
    }

    [Test]
    public async Task EmbeddedDoubleQuote_Throws()
    {
        await Assert.That(() => CommandLineArgumentEscaper.ToCmdSafeArgument("has a \" in it")).Throws<ArgumentException>();
    }

    [Test]
    public async Task TrailingBackslash_IsDoubled()
    {
        await Assert.That(CommandLineArgumentEscaper.ToCmdSafeArgument(@"trailing backslash \")).IsEqualTo("\"trailing backslash \\\\\"");
    }

    [Test]
    public async Task MidStringBackslash_IsLeftAlone()
    {
        await Assert.That(CommandLineArgumentEscaper.ToCmdSafeArgument(@"C:\some\path then text")).IsEqualTo("\"C:\\some\\path then text\"");
    }

    [Test]
    [Arguments('&')]
    [Arguments('|')]
    [Arguments('<')]
    [Arguments('>')]
    [Arguments('^')]
    [Arguments('(')]
    [Arguments(')')]
    [Arguments('!')]
    public async Task CmdMetacharacters_AreLeftLiteralInsideQuotes(char metachar)
    {
        var raw = $"before{metachar}after";
        await Assert.That(CommandLineArgumentEscaper.ToCmdSafeArgument(raw)).IsEqualTo($"\"{raw}\"");
    }

    [Test]
    public async Task Percent_TogglesOutOfQuotesWithCaretEscape()
    {
        await Assert.That(CommandLineArgumentEscaper.ToCmdSafeArgument("100% done")).IsEqualTo("\"100\"^%\" done\"");
    }

    [Test]
    public async Task PercentAtStart_StillProducesAValidToggle()
    {
        await Assert.That(CommandLineArgumentEscaper.ToCmdSafeArgument("%VAR")).IsEqualTo("\"\"^%\"VAR\"");
    }

    [Test]
    public async Task PercentAtEnd_StillProducesAValidToggle()
    {
        await Assert.That(CommandLineArgumentEscaper.ToCmdSafeArgument("VAR%")).IsEqualTo("\"VAR\"^%\"\"");
    }

    [Test]
    public async Task ConsecutivePercents_EachGetTheirOwnToggle()
    {
        await Assert.That(CommandLineArgumentEscaper.ToCmdSafeArgument("%%")).IsEqualTo("\"\"^%\"\"^%\"\"");
    }

    [Test]
    public async Task RealNewlines_FlattenToLiteralBackslashN()
    {
        await Assert.That(CommandLineArgumentEscaper.ToCmdSafeArgument("line one\nline two")).IsEqualTo("\"line one\\nline two\"");
        await Assert.That(CommandLineArgumentEscaper.ToCmdSafeArgument("line one\r\nline two")).IsEqualTo("\"line one\\nline two\"");
        await Assert.That(CommandLineArgumentEscaper.ToCmdSafeArgument("line one\rline two")).IsEqualTo("\"line one\\nline two\"");
    }

    [Test]
    public async Task KitchenSink_CombinesEverythingWithoutThrowing()
    {
        var raw = "Fix the 50%^ bug & ship it | done <now> (please)!\nAlso check C:\\temp\\";
        var result = CommandLineArgumentEscaper.ToCmdSafeArgument(raw);

        await Assert.That(result.StartsWith('"')).IsTrue();
        await Assert.That(result.EndsWith('"')).IsTrue();
        await Assert.That(result.Contains('\n')).IsFalse();
        await Assert.That(result.Contains('\r')).IsFalse();
    }
}
