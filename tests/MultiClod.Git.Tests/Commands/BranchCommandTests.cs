using MultiClod.Git.Commands;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.Git.Tests.Commands;

// Sample output below was captured from real git (2.x) against a throwaway clone.
public sealed class BranchCommandTests
{
    [Test]
    public async Task ListLocal_ReturnsOneNamePerLine()
    {
        var runner = RunnerMock.Succeeding("main\nfeature/x\n");

        var result = await new GitListLocalBranches(runner.Object).ListAsync("C:\\repo", CancellationToken.None);

        await Assert.That(result).IsEquivalentTo(["main", "feature/x"]);
        await Assert.That(runner.Single.Args).IsEquivalentTo(["branch", "--format=%(refname:short)"]);
    }

    [Test]
    public async Task ListLocal_EmptyOutput_ReturnsEmpty()
    {
        var runner = RunnerMock.Succeeding("");

        var result = await new GitListLocalBranches(runner.Object).ListAsync("C:\\repo", CancellationToken.None);

        await Assert.That(result).IsEmpty();
    }

    [Test]
    public async Task ListRemote_ParsesFullAndShortNamePairs()
    {
        var runner = RunnerMock.Succeeding("refs/remotes/origin/main\torigin/main\nrefs/remotes/origin/other\torigin/other\n");

        var result = await new GitListRemoteBranches(runner.Object).ListAsync("C:\\repo", CancellationToken.None);

        await Assert.That(result).IsEquivalentTo(
        [
            new GitRemoteBranch("refs/remotes/origin/main", "origin/main"),
            new GitRemoteBranch("refs/remotes/origin/other", "origin/other"),
        ]);
        await Assert.That(runner.Single.Args).IsEquivalentTo(["branch", "-r", "--format=%(refname)%09%(refname:short)"]);
    }

    [Test]
    public async Task ListRemote_KeepsHeadAliasWithItsCollapsedShortName()
    {
        // For the HEAD alias git collapses the short name to just the remote's name.
        var runner = RunnerMock.Succeeding("refs/remotes/origin/HEAD\torigin\nrefs/remotes/origin/main\torigin/main\n");

        var result = await new GitListRemoteBranches(runner.Object).ListAsync("C:\\repo", CancellationToken.None);

        await Assert.That(result[0]).IsEqualTo(new GitRemoteBranch("refs/remotes/origin/HEAD", "origin"));
        await Assert.That(result).Count().IsEqualTo(2);
    }

    [Test]
    public async Task ListRemote_IgnoresLinesWithoutATab()
    {
        var runner = RunnerMock.Succeeding("garbage\nrefs/remotes/origin/main\torigin/main\n");

        var result = await new GitListRemoteBranches(runner.Object).ListAsync("C:\\repo", CancellationToken.None);

        await Assert.That(result).Count().IsEqualTo(1);
    }

    [Test]
    public async Task BranchContains_PassesCommitAndTrimsIndentedNames()
    {
        var runner = RunnerMock.Succeeding("  origin/main\n  origin/other\n");

        var result = await new GitBranchContains(runner.Object).RemoteBranchesContainingAsync("C:\\repo", "abc123", CancellationToken.None);

        await Assert.That(result).IsEquivalentTo(["origin/main", "origin/other"]);
        await Assert.That(runner.Single.Args).IsEquivalentTo(["branch", "-r", "--contains", "abc123"]);
    }

    [Test]
    public async Task BranchContains_NoBranches_ReturnsEmpty()
    {
        var runner = RunnerMock.Succeeding("");

        var result = await new GitBranchContains(runner.Object).RemoteBranchesContainingAsync("C:\\repo", "abc123", CancellationToken.None);

        await Assert.That(result).IsEmpty();
    }
}
