using System;
using MultiClod.App.Git;
using MultiClod.Git.Operations;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class WorktreeRemovalModelTests
{
    [Test]
    public async Task IsWorktree_DelegatesToRepository()
    {
        var repository = new FakeRepositoryInspector { LinkedWorktree = true };
        var model = new WorktreeRemovalModel(repository, new FakeWorkingTreeStatusProvider(), new FakeWorktreeManager());

        await Assert.That(await model.IsWorktreeAsync("C:\\repo.worktrees\\fix-login")).IsTrue();
    }

    [Test]
    public async Task GetStatus_ReportsDirtySubmodules()
    {
        var statusProvider = new FakeWorkingTreeStatusProvider
        {
            Status = new WorkingTreeStatus(
                IsDirty: true,
                DirtySubmodulePaths: ["libs/vendored"],
                IsDirtyIgnoringSubmoduleRefs: true,
                HasUnpushedCommits: false,
                UnpushedSubmodulePaths: []),
        };
        var model = new WorktreeRemovalModel(new FakeRepositoryInspector(), statusProvider, new FakeWorktreeManager());

        var status = await model.GetStatusAsync("C:\\repo.worktrees\\fix-login");

        await Assert.That(status.IsDirty).IsTrue();
        await Assert.That(status.DirtySubmodulePaths).IsEquivalentTo(["libs/vendored"]);
    }

    [Test]
    public async Task IsClean_NonAggregateRepository_UsesRawIsDirty()
    {
        // A submodule-pointer-only bump: raw IsDirty is true (blocking outside Aggregate
        // Repository mode) even though IsDirtyIgnoringSubmoduleRefs is false.
        var status = new WorkingTreeStatus(
            IsDirty: true,
            DirtySubmodulePaths: [],
            IsDirtyIgnoringSubmoduleRefs: false,
            HasUnpushedCommits: false,
            UnpushedSubmodulePaths: []);
        var model = new WorktreeRemovalModel(new FakeRepositoryInspector(), new FakeWorkingTreeStatusProvider(), new FakeWorktreeManager());

        await Assert.That(model.IsClean(status, isAggregateRepository: false)).IsFalse();
    }

    [Test]
    public async Task IsClean_AggregateRepository_IgnoresSubmoduleRefOnlyDirtiness()
    {
        var status = new WorkingTreeStatus(
            IsDirty: true,
            DirtySubmodulePaths: [],
            IsDirtyIgnoringSubmoduleRefs: false,
            HasUnpushedCommits: false,
            UnpushedSubmodulePaths: []);
        var model = new WorktreeRemovalModel(new FakeRepositoryInspector(), new FakeWorkingTreeStatusProvider(), new FakeWorktreeManager());

        await Assert.That(model.IsClean(status, isAggregateRepository: true)).IsTrue();
    }

    [Test]
    public async Task IsClean_OwnUnpushedCommits_AlwaysBlocksRegardlessOfAggregateRepository()
    {
        var status = new WorkingTreeStatus(
            IsDirty: false,
            DirtySubmodulePaths: [],
            IsDirtyIgnoringSubmoduleRefs: false,
            HasUnpushedCommits: true,
            UnpushedSubmodulePaths: []);
        var model = new WorktreeRemovalModel(new FakeRepositoryInspector(), new FakeWorkingTreeStatusProvider(), new FakeWorktreeManager());

        await Assert.That(model.IsClean(status, isAggregateRepository: false)).IsFalse();
        await Assert.That(model.IsClean(status, isAggregateRepository: true)).IsFalse();
    }

    [Test]
    public async Task IsClean_UnpushedSubmodules_AlwaysBlocksRegardlessOfAggregateRepository()
    {
        var status = new WorkingTreeStatus(
            IsDirty: false,
            DirtySubmodulePaths: [],
            IsDirtyIgnoringSubmoduleRefs: false,
            HasUnpushedCommits: false,
            UnpushedSubmodulePaths: ["libs/vendored"]);
        var model = new WorktreeRemovalModel(new FakeRepositoryInspector(), new FakeWorkingTreeStatusProvider(), new FakeWorktreeManager());

        await Assert.That(model.IsClean(status, isAggregateRepository: false)).IsFalse();
        await Assert.That(model.IsClean(status, isAggregateRepository: true)).IsFalse();
    }

    [Test]
    public async Task IsClean_DirtySubmodules_AlwaysBlocksRegardlessOfAggregateRepository()
    {
        var status = new WorkingTreeStatus(
            IsDirty: false,
            DirtySubmodulePaths: ["libs/vendored"],
            IsDirtyIgnoringSubmoduleRefs: false,
            HasUnpushedCommits: false,
            UnpushedSubmodulePaths: []);
        var model = new WorktreeRemovalModel(new FakeRepositoryInspector(), new FakeWorkingTreeStatusProvider(), new FakeWorktreeManager());

        await Assert.That(model.IsClean(status, isAggregateRepository: false)).IsFalse();
        await Assert.That(model.IsClean(status, isAggregateRepository: true)).IsFalse();
    }

    [Test]
    public async Task IsAggregateRepository_DisabledSetting_AlwaysFalse()
    {
        var repository = new FakeRepositoryInspector { RepositoryName = "agg-payroll", TopLevelSubmoduleCount = 3 };
        var model = new WorktreeRemovalModel(repository, new FakeWorkingTreeStatusProvider(), new FakeWorktreeManager());

        var settings = new AggregateRepositorySettings(Enabled: false, MinimumSubmoduleCount: 2, Patterns: ["*"]);

        await Assert.That(await model.IsAggregateRepositoryAsync("C:\\repo", settings)).IsFalse();
    }

    [Test]
    public async Task IsAggregateRepository_BelowMinimumSubmoduleCount_False()
    {
        var repository = new FakeRepositoryInspector { RepositoryName = "agg-payroll", TopLevelSubmoduleCount = 1 };
        var model = new WorktreeRemovalModel(repository, new FakeWorkingTreeStatusProvider(), new FakeWorktreeManager());

        var settings = new AggregateRepositorySettings(Enabled: true, MinimumSubmoduleCount: 2, Patterns: ["*"]);

        await Assert.That(await model.IsAggregateRepositoryAsync("C:\\repo", settings)).IsFalse();
    }

    [Test]
    public async Task IsAggregateRepository_NameDoesNotMatchPattern_False()
    {
        var repository = new FakeRepositoryInspector { RepositoryName = "myrepo", TopLevelSubmoduleCount = 3 };
        var model = new WorktreeRemovalModel(repository, new FakeWorkingTreeStatusProvider(), new FakeWorktreeManager());

        var settings = new AggregateRepositorySettings(Enabled: true, MinimumSubmoduleCount: 2, Patterns: ["agg-*"]);

        await Assert.That(await model.IsAggregateRepositoryAsync("C:\\repo", settings)).IsFalse();
    }

    [Test]
    public async Task IsAggregateRepository_MeetsCountAndPattern_True()
    {
        var repository = new FakeRepositoryInspector { RepositoryName = "agg-payroll", TopLevelSubmoduleCount = 3 };
        var model = new WorktreeRemovalModel(repository, new FakeWorkingTreeStatusProvider(), new FakeWorktreeManager());

        var settings = new AggregateRepositorySettings(Enabled: true, MinimumSubmoduleCount: 2, Patterns: ["agg-*"]);

        await Assert.That(await model.IsAggregateRepositoryAsync("C:\\repo", settings)).IsTrue();
    }

    [Test]
    public async Task IsAggregateRepository_ZeroMinimumSubmoduleCount_MatchesOnPatternAlone()
    {
        var repository = new FakeRepositoryInspector { RepositoryName = "agg-payroll", TopLevelSubmoduleCount = 0 };
        var model = new WorktreeRemovalModel(repository, new FakeWorkingTreeStatusProvider(), new FakeWorktreeManager());

        var settings = new AggregateRepositorySettings(Enabled: true, MinimumSubmoduleCount: 0, Patterns: ["agg-*"]);

        await Assert.That(await model.IsAggregateRepositoryAsync("C:\\repo", settings)).IsTrue();
    }

    [Test]
    public async Task Remove_ResolvesMainRepoRootBeforeCallingWorktree()
    {
        var repository = new FakeRepositoryInspector { MainRepoRoot = "C:\\repo" };
        var worktree = new FakeWorktreeManager { RemoveResult = true };
        var model = new WorktreeRemovalModel(repository, new FakeWorkingTreeStatusProvider(), worktree);

        var result = await model.RemoveAsync("C:\\repo.worktrees\\fix-login");

        await Assert.That(result.Success).IsTrue();
        await Assert.That(worktree.LastRepoRoot).IsEqualTo("C:\\repo");
        await Assert.That(result.Error).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task Remove_Failure_PassesThroughError()
    {
        var repository = new FakeRepositoryInspector { MainRepoRoot = "C:\\repo" };
        var worktree = new FakeWorktreeManager { RemoveResult = false, RemoveError = "worktree is locked" };
        var model = new WorktreeRemovalModel(repository, new FakeWorkingTreeStatusProvider(), worktree);

        var result = await model.RemoveAsync("C:\\repo.worktrees\\fix-login");

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Error).IsEqualTo("worktree is locked");
    }

    [Test]
    public async Task Remove_NoMainRepoRoot_FailsWithoutCallingWorktree()
    {
        var repository = new FakeRepositoryInspector { MainRepoRoot = null };
        var worktree = new FakeWorktreeManager { RemoveResult = true };
        var model = new WorktreeRemovalModel(repository, new FakeWorkingTreeStatusProvider(), worktree);

        var result = await model.RemoveAsync("C:\\repo.worktrees\\fix-login");

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Error).IsNotEmpty();
        await Assert.That(worktree.LastRepoRoot).IsNull();
    }
}
