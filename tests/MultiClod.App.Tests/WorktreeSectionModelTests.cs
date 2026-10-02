using System;
using MultiClod.App.Git;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class WorktreeSectionModelTests
{
    [Test]
    public async Task GetBranchOptions_PinsLocalFormOfDefaultBranch()
    {
        var repository = new FakeRepositoryInspector
        {
            LocalBranches = ["main", "feature-a"],
            RemoteBranches = ["origin/main", "origin/feature-b"],
            DefaultRemoteBranch = "origin/main",
        };
        var model = new WorktreeSectionModel(repository, new FakeWorktreeManager());

        var options = await model.GetBranchOptionsAsync("C:\\repo");

        await Assert.That(options.Branches).IsEquivalentTo(["main", "feature-a", "origin/feature-b"]);
        await Assert.That(options.Branches[0]).IsEqualTo("main");
    }

    [Test]
    public async Task GetBranchOptions_PinsRemoteFormWhenNoLocalBranchExists()
    {
        var repository = new FakeRepositoryInspector
        {
            LocalBranches = ["feature-a"],
            RemoteBranches = ["origin/main"],
            DefaultRemoteBranch = "origin/main",
        };
        var model = new WorktreeSectionModel(repository, new FakeWorktreeManager());

        var options = await model.GetBranchOptionsAsync("C:\\repo");

        await Assert.That(options.Branches[0]).IsEqualTo("origin/main");
    }

    [Test]
    public async Task GetBranchOptions_DoesNotDuplicateARemoteBranchAlreadyTrackedLocally()
    {
        var repository = new FakeRepositoryInspector
        {
            LocalBranches = ["main"],
            RemoteBranches = ["origin/main"],
            DefaultRemoteBranch = null,
        };
        var model = new WorktreeSectionModel(repository, new FakeWorktreeManager());

        var options = await model.GetBranchOptionsAsync("C:\\repo");

        await Assert.That(options.Branches).IsEquivalentTo(["main"]);
    }

    [Test]
    public async Task GetBranchOptions_SortsRemainingBranchesCaseInsensitively()
    {
        var repository = new FakeRepositoryInspector
        {
            LocalBranches = ["zeta", "Alpha", "beta"],
            RemoteBranches = [],
            DefaultRemoteBranch = null,
        };
        var model = new WorktreeSectionModel(repository, new FakeWorktreeManager());

        var options = await model.GetBranchOptionsAsync("C:\\repo");

        await Assert.That(options.Branches).IsEquivalentTo(["Alpha", "beta", "zeta"]);
    }

    [Test]
    public async Task GetBranchOptions_PreselectsCurrentBranchWhenPresent()
    {
        var repository = new FakeRepositoryInspector
        {
            LocalBranches = ["main", "feature-a"],
            RemoteBranches = [],
            CurrentBranch = "feature-a",
        };
        var model = new WorktreeSectionModel(repository, new FakeWorktreeManager());

        var options = await model.GetBranchOptionsAsync("C:\\repo");

        await Assert.That(options.PreselectedBranch).IsEqualTo("feature-a");
    }

    [Test]
    public async Task GetBranchOptions_NoPreselectionWhenHeadIsDetached()
    {
        var repository = new FakeRepositoryInspector
        {
            LocalBranches = ["main"],
            RemoteBranches = [],
            CurrentBranch = null,
        };
        var model = new WorktreeSectionModel(repository, new FakeWorktreeManager());

        var options = await model.GetBranchOptionsAsync("C:\\repo");

        await Assert.That(options.PreselectedBranch).IsNull();
    }

    [Test]
    public async Task TryDetectRepo_NotARepo_ReturnsNull()
    {
        var model = new WorktreeSectionModel(new FakeRepositoryInspector { IsRepo = false }, new FakeWorktreeManager());

        var repoRoot = await model.TryDetectRepoAsync("C:\\not-a-repo");

        await Assert.That(repoRoot).IsNull();
    }

    [Test]
    public async Task CreateWorktree_Success_PassesThroughWorktreePath()
    {
        var worktree = new FakeWorktreeManager { CreateResult = true, WorktreePath = "C:\\repo.worktrees\\fix-login" };
        var model = new WorktreeSectionModel(new FakeRepositoryInspector(), worktree);

        var result = await model.CreateWorktreeAsync("C:\\repo", "fix-login", "main", worktreeRootFolder: null);

        await Assert.That(result.Success).IsTrue();
        await Assert.That(result.WorktreePath).IsEqualTo("C:\\repo.worktrees\\fix-login");
        await Assert.That(result.Error).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task CreateWorktree_Failure_PassesThroughError()
    {
        var worktree = new FakeWorktreeManager { CreateResult = false, Error = "branch already exists" };
        var model = new WorktreeSectionModel(new FakeRepositoryInspector(), worktree);

        var result = await model.CreateWorktreeAsync("C:\\repo", "fix-login", "main", worktreeRootFolder: null);

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.WorktreePath).IsEqualTo(string.Empty);
        await Assert.That(result.Error).IsEqualTo("branch already exists");
    }

    [Test]
    public async Task CreateWorktree_PassesRepositoryNameAndRootFolderThrough()
    {
        var worktree = new FakeWorktreeManager { CreateResult = true, WorktreePath = "C:\\wt\\my-repo.stuff" };
        var repository = new FakeRepositoryInspector { RepositoryName = "my-repo" };
        var model = new WorktreeSectionModel(repository, worktree);

        var result = await model.CreateWorktreeAsync("C:\\repo", "stuff", "main", worktreeRootFolder: "C:\\wt");

        await Assert.That(result.Success).IsTrue();
        await Assert.That(result.WorktreePath).IsEqualTo("C:\\wt\\my-repo.stuff");
        await Assert.That(worktree.ReceivedRepositoryName).IsEqualTo("my-repo");
        await Assert.That(worktree.ReceivedWorktreeRootFolder).IsEqualTo("C:\\wt");
    }
}
