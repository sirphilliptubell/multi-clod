using MultiClod.App.Git;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class AggregateRepositoryPatternMatcherTests
{
    [Test]
    public async Task Matches_StarPattern_MatchesAnyName()
    {
        await Assert.That(AggregateRepositoryPatternMatcher.Matches("myrepo", ["*"])).IsTrue();
    }

    [Test]
    public async Task Matches_PrefixWildcard_MatchesPrefixedName()
    {
        await Assert.That(AggregateRepositoryPatternMatcher.Matches("agg-payroll", ["agg-*"])).IsTrue();
    }

    [Test]
    public async Task Matches_PrefixWildcard_DoesNotMatchNonPrefixedName()
    {
        await Assert.That(AggregateRepositoryPatternMatcher.Matches("myrepo", ["agg-*"])).IsFalse();
    }

    [Test]
    public async Task Matches_SuffixWildcard_MatchesSuffixedName()
    {
        await Assert.That(AggregateRepositoryPatternMatcher.Matches("payroll-agg", ["*-agg"])).IsTrue();
    }

    [Test]
    public async Task Matches_ExactPattern_MatchesOnlyExactName()
    {
        await Assert.That(AggregateRepositoryPatternMatcher.Matches("myrepo", ["myrepo"])).IsTrue();
        await Assert.That(AggregateRepositoryPatternMatcher.Matches("myrepo2", ["myrepo"])).IsFalse();
    }

    [Test]
    public async Task Matches_IsCaseInsensitive()
    {
        await Assert.That(AggregateRepositoryPatternMatcher.Matches("MyRepo", ["myrepo"])).IsTrue();
    }

    [Test]
    public async Task Matches_EmptyPatternList_NeverMatches()
    {
        await Assert.That(AggregateRepositoryPatternMatcher.Matches("myrepo", [])).IsFalse();
    }

    [Test]
    public async Task Matches_AnyPatternMatching_IsEnough()
    {
        await Assert.That(AggregateRepositoryPatternMatcher.Matches("myrepo", ["agg-*", "myrepo", "other-*"])).IsTrue();
    }
}
