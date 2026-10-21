using MultiClod.App.Costs;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class SubscriptionPeriodTests
{
    [Test]
    public async Task StartFor_DayAlreadyPassedThisMonth_UsesThisMonth()
    {
        await Assert.That(SubscriptionPeriod.StartFor(new DateOnly(2026, 10, 21), 14)).IsEqualTo(new DateOnly(2026, 10, 14));
    }

    [Test]
    public async Task StartFor_DayIsToday_UsesToday()
    {
        await Assert.That(SubscriptionPeriod.StartFor(new DateOnly(2026, 10, 14), 14)).IsEqualTo(new DateOnly(2026, 10, 14));
    }

    [Test]
    public async Task StartFor_DayNotYetReached_UsesPreviousMonth()
    {
        await Assert.That(SubscriptionPeriod.StartFor(new DateOnly(2026, 11, 10), 14)).IsEqualTo(new DateOnly(2026, 10, 14));
    }

    [Test]
    public async Task StartFor_Day31InShortMonth_ClampsToLastDay()
    {
        await Assert.That(SubscriptionPeriod.StartFor(new DateOnly(2027, 3, 5), 31)).IsEqualTo(new DateOnly(2027, 2, 28));
    }

    [Test]
    public async Task StartFor_JanuaryBeforeDay_RollsBackToPreviousYear()
    {
        await Assert.That(SubscriptionPeriod.StartFor(new DateOnly(2027, 1, 3), 14)).IsEqualTo(new DateOnly(2026, 12, 14));
    }
}
