using MultiClod.App.ClaudeSettings;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class SessionRetentionTests
{
    [Test]
    [Arguments("1", 1)]
    [Arguments(" 45 ", 45)]
    [Arguments("36500", 36500)]
    public async Task TryParseCustom_WholeNumberInRange_IsAccepted(string text, int expected)
    {
        await Assert.That(SessionRetention.TryParseCustom(text, out var retention)).IsTrue();
        await Assert.That(retention.Days).IsEqualTo(expected);
    }

    [Test]
    [Arguments("")]
    [Arguments("0")]
    [Arguments("-5")]
    [Arguments("1.5")]
    [Arguments("abc")]
    [Arguments("36501")]
    [Arguments("99999999999999")]
    public async Task TryParseCustom_AnythingElse_IsRejected(string text)
    {
        await Assert.That(SessionRetention.TryParseCustom(text, out _)).IsFalse();
    }

    [Test]
    public async Task IsShorterThan_ComparesWhatClaudeWouldActuallyApply()
    {
        var absent = SessionRetention.Default;
        var invalid = SessionRetention.Invalid("0");
        var year = SessionRetention.FromDays(365);

        await Assert.That(SessionRetention.FromDays(60).IsShorterThan(year)).IsTrue();
        await Assert.That(absent.IsShorterThan(year)).IsTrue();
        await Assert.That(year.IsShorterThan(invalid)).IsTrue();
        await Assert.That(SessionRetention.FromDays(7).IsShorterThan(absent)).IsTrue();

        await Assert.That(SessionRetention.FromDays(30).IsShorterThan(absent)).IsFalse();
        await Assert.That(SessionRetention.FromDays(90).IsShorterThan(absent)).IsFalse();
        await Assert.That(year.IsShorterThan(year)).IsFalse();
    }
}
