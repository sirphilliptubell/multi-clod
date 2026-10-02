using MultiClod.Git.Commands;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.Git.Tests.Commands;

public sealed class WorktreeCommandTests
{
    [Test]
    public async Task Add_NewBranchFromBase_UsesDashBBranchPathBaseOrder()
    {
        var runner = RunnerMock.Succeeding();

        await new GitWorktreeAdd(runner.Object).AddAsync(
            "C:\\repo",
            "C:\\repo.worktrees\\fix",
            o =>
            {
                o.NewBranch = "fix";
                o.CommitIsh = "origin/main";
            },
            CancellationToken.None);

        await Assert.That(runner.Single.Args).IsEquivalentTo(["worktree", "add", "-b", "fix", "C:\\repo.worktrees\\fix", "origin/main"]);
        await Assert.That(runner.Single.WorkingDirectory).IsEqualTo("C:\\repo");
    }

    [Test]
    public async Task Add_ExistingBranch_PassesPathThenBranch()
    {
        var runner = RunnerMock.Succeeding();

        await new GitWorktreeAdd(runner.Object).AddAsync("C:\\repo", "C:\\wt\\x", o => o.CommitIsh = "feature", CancellationToken.None);

        await Assert.That(runner.Single.Args).IsEquivalentTo(["worktree", "add", "C:\\wt\\x", "feature"]);
    }

    [Test]
    public async Task Add_NoOptions_PassesOnlyPath()
    {
        var runner = RunnerMock.Succeeding();

        await new GitWorktreeAdd(runner.Object).AddAsync("C:\\repo", "C:\\wt\\x", null, CancellationToken.None);

        await Assert.That(runner.Single.Args).IsEquivalentTo(["worktree", "add", "C:\\wt\\x"]);
        await Assert.That(runner.Single.OnOutputLine).IsNull();
    }

    [Test]
    public async Task Add_PathWithSpaces_IsASingleArgument()
    {
        var runner = RunnerMock.Succeeding();

        await new GitWorktreeAdd(runner.Object).AddAsync("C:\\my repo", "C:\\my repo.worktrees\\a b", null, CancellationToken.None);

        await Assert.That(runner.Single.Args[2]).IsEqualTo("C:\\my repo.worktrees\\a b");
    }

    [Test]
    public async Task Add_WithCallback_StreamsLinesWhileRunning()
    {
        var runner = RunnerMock.Succeeding().Emitting("Preparing worktree (new branch 'fix')", "HEAD is now at f39b56e init");
        var lines = new List<string>();

        await new GitWorktreeAdd(runner.Object).AddAsync("C:\\repo", "C:\\wt\\x", o => o.OnOutputLine = lines.Add, CancellationToken.None);

        await Assert.That(lines).Count().IsEqualTo(2);
        await Assert.That(runner.Single.OnOutputLine).IsNotNull();
    }

    [Test]
    public async Task Add_Failure_ThrowsWithGitsOwnText()
    {
        var runner = RunnerMock.Failing(128, "fatal: a branch named 'fix' already exists");

        var exception = await Assert.That(async () => await new GitWorktreeAdd(runner.Object).AddAsync("C:\\repo", "C:\\wt\\x", o => o.NewBranch = "fix", CancellationToken.None))
            .Throws<GitCommandFailedException>();

        await Assert.That(exception!.StandardError).Contains("already exists");
    }

    [Test]
    public async Task Remove_Default_OmitsForce()
    {
        var runner = RunnerMock.Succeeding();

        await new GitWorktreeRemove(runner.Object).RemoveAsync("C:\\repo", "C:\\wt\\x", null, CancellationToken.None);

        await Assert.That(runner.Single.Args).IsEquivalentTo(["worktree", "remove", "C:\\wt\\x"]);
    }

    [Test]
    public async Task Remove_Force_AddsForceBeforePath()
    {
        var runner = RunnerMock.Succeeding();

        await new GitWorktreeRemove(runner.Object).RemoveAsync("C:\\repo", "C:\\wt\\x", o => o.Force = true, CancellationToken.None);

        await Assert.That(runner.Single.Args).IsEquivalentTo(["worktree", "remove", "--force", "C:\\wt\\x"]);
    }
}
