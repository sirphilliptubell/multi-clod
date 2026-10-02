using System;
using System.Threading;
using MultiClod.App.Git;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class WorktreeRemovalModelTests
{
    [Test]
    public async Task IsWorktree_DelegatesToRepository()
    {
        var repository = new FakeGitRepository { LinkedWorktree = true };
        var model = new WorktreeRemovalModel(repository, new FakeGitWorktree());

        await Assert.That(model.IsWorktree("C:\\repo.worktrees\\fix-login")).IsTrue();
    }

    [Test]
    public async Task GetStatus_ReportsDirtySubmodules()
    {
        var repository = new FakeGitRepository
        {
            Status = new WorkingTreeStatus(
                IsDirty: true,
                DirtySubmodulePaths: ["libs/vendored"],
                IsDirtyIgnoringSubmoduleRefs: true,
                HasUnpushedCommits: false,
                UnpushedSubmodulePaths: []),
        };
        var model = new WorktreeRemovalModel(repository, new FakeGitWorktree());

        var status = model.GetStatus("C:\\repo.worktrees\\fix-login");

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
        var model = new WorktreeRemovalModel(new FakeGitRepository(), new FakeGitWorktree());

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
        var model = new WorktreeRemovalModel(new FakeGitRepository(), new FakeGitWorktree());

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
        var model = new WorktreeRemovalModel(new FakeGitRepository(), new FakeGitWorktree());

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
        var model = new WorktreeRemovalModel(new FakeGitRepository(), new FakeGitWorktree());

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
        var model = new WorktreeRemovalModel(new FakeGitRepository(), new FakeGitWorktree());

        await Assert.That(model.IsClean(status, isAggregateRepository: false)).IsFalse();
        await Assert.That(model.IsClean(status, isAggregateRepository: true)).IsFalse();
    }

    [Test]
    public async Task IsAggregateRepository_DisabledSetting_AlwaysFalse()
    {
        var repository = new FakeGitRepository { RepositoryName = "agg-payroll", TopLevelSubmoduleCount = 3 };
        var model = new WorktreeRemovalModel(repository, new FakeGitWorktree());

        var settings = new AggregateRepositorySettings(Enabled: false, MinimumSubmoduleCount: 2, Patterns: ["*"]);

        await Assert.That(model.IsAggregateRepository("C:\\repo", settings)).IsFalse();
    }

    [Test]
    public async Task IsAggregateRepository_BelowMinimumSubmoduleCount_False()
    {
        var repository = new FakeGitRepository { RepositoryName = "agg-payroll", TopLevelSubmoduleCount = 1 };
        var model = new WorktreeRemovalModel(repository, new FakeGitWorktree());

        var settings = new AggregateRepositorySettings(Enabled: true, MinimumSubmoduleCount: 2, Patterns: ["*"]);

        await Assert.That(model.IsAggregateRepository("C:\\repo", settings)).IsFalse();
    }

    [Test]
    public async Task IsAggregateRepository_NameDoesNotMatchPattern_False()
    {
        var repository = new FakeGitRepository { RepositoryName = "myrepo", TopLevelSubmoduleCount = 3 };
        var model = new WorktreeRemovalModel(repository, new FakeGitWorktree());

        var settings = new AggregateRepositorySettings(Enabled: true, MinimumSubmoduleCount: 2, Patterns: ["agg-*"]);

        await Assert.That(model.IsAggregateRepository("C:\\repo", settings)).IsFalse();
    }

    [Test]
    public async Task IsAggregateRepository_MeetsCountAndPattern_True()
    {
        var repository = new FakeGitRepository { RepositoryName = "agg-payroll", TopLevelSubmoduleCount = 3 };
        var model = new WorktreeRemovalModel(repository, new FakeGitWorktree());

        var settings = new AggregateRepositorySettings(Enabled: true, MinimumSubmoduleCount: 2, Patterns: ["agg-*"]);

        await Assert.That(model.IsAggregateRepository("C:\\repo", settings)).IsTrue();
    }

    [Test]
    public async Task IsAggregateRepository_ZeroMinimumSubmoduleCount_MatchesOnPatternAlone()
    {
        var repository = new FakeGitRepository { RepositoryName = "agg-payroll", TopLevelSubmoduleCount = 0 };
        var model = new WorktreeRemovalModel(repository, new FakeGitWorktree());

        var settings = new AggregateRepositorySettings(Enabled: true, MinimumSubmoduleCount: 0, Patterns: ["agg-*"]);

        await Assert.That(model.IsAggregateRepository("C:\\repo", settings)).IsTrue();
    }

    [Test]
    public async Task TryRemove_ResolvesMainRepoRootBeforeCallingWorktree()
    {
        var repository = new FakeGitRepository { MainRepoRoot = "C:\\repo" };
        var worktree = new FakeGitWorktree { RemoveResult = true };
        var model = new WorktreeRemovalModel(repository, worktree);

        var result = model.TryRemove("C:\\repo.worktrees\\fix-login", out var error);

        await Assert.That(result).IsTrue();
        await Assert.That(worktree.LastRepoRoot).IsEqualTo("C:\\repo");
        await Assert.That(error).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task TryRemove_Failure_PassesThroughError()
    {
        var repository = new FakeGitRepository { MainRepoRoot = "C:\\repo" };
        var worktree = new FakeGitWorktree { RemoveResult = false, RemoveError = "worktree is locked" };
        var model = new WorktreeRemovalModel(repository, worktree);

        var result = model.TryRemove("C:\\repo.worktrees\\fix-login", out var error);

        await Assert.That(result).IsFalse();
        await Assert.That(error).IsEqualTo("worktree is locked");
    }

    [Test]
    public async Task TryRemove_NoMainRepoRoot_FailsWithoutCallingWorktree()
    {
        var repository = new FakeGitRepository { MainRepoRoot = null };
        var worktree = new FakeGitWorktree { RemoveResult = true };
        var model = new WorktreeRemovalModel(repository, worktree);

        var result = model.TryRemove("C:\\repo.worktrees\\fix-login", out var error);

        await Assert.That(result).IsFalse();
        await Assert.That(error).IsNotEmpty();
        await Assert.That(worktree.LastRepoRoot).IsNull();
    }

    private sealed class FakeGitRepository : IGitRepository
    {
        public bool LinkedWorktree { get; set; }

        public string? MainRepoRoot { get; set; }

        public WorkingTreeStatus Status { get; set; }

        public string RepositoryName { get; set; } = string.Empty;

        public int TopLevelSubmoduleCount { get; set; }

        public bool TryGetRepoRoot(string folder, out string repoRoot)
        {
            repoRoot = folder;
            return true;
        }

        public IReadOnlyList<string> GetLocalBranches(string repoRoot) => [];

        public IReadOnlyList<string> GetRemoteBranches(string repoRoot) => [];

        public string? GetDefaultRemoteBranch(string repoRoot) => null;

        public string? GetCurrentBranch(string repoRoot) => null;

        public bool IsLinkedWorktree(string folder) => this.LinkedWorktree;

        public string? GetMainRepoRoot(string folder) => this.MainRepoRoot;

        public WorkingTreeStatus GetWorkingTreeStatus(string folder, IProgress<WorktreeCheckProgress>? progress, CancellationToken cancellationToken) => this.Status;

        public string GetRepositoryName(string folder) => this.RepositoryName;

        public int GetTopLevelSubmoduleCount(string folder) => this.TopLevelSubmoduleCount;
    }

    private sealed class FakeGitWorktree : IGitWorktree
    {
        public bool RemoveResult { get; set; }

        public string RemoveError { get; set; } = string.Empty;

        public string? LastRepoRoot { get; private set; }

        public bool TryCreate(string repoRoot, string worktreeName, string baseBranch, string repositoryName, string? worktreeRootFolder, out string worktreePath, out string error)
        {
            worktreePath = string.Empty;
            error = string.Empty;
            return false;
        }

        public bool TryCreateFromRef(string repoRoot, string toBranchName, bool toBranchExistsLocally, string fromBranch, string repositoryName, string? worktreeRootFolder, out string worktreePath, out string error)
        {
            worktreePath = string.Empty;
            error = string.Empty;
            return false;
        }

        public bool TryRemove(string repoRoot, string worktreePath, out string error)
        {
            this.LastRepoRoot = repoRoot;
            error = this.RemoveResult ? string.Empty : this.RemoveError;
            return this.RemoveResult;
        }

        public bool TryCheckoutSubmodules(string worktreePath, bool recursive, out string error)
        {
            error = string.Empty;
            return true;
        }
    }
}
