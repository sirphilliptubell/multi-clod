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
            Status = new WorkingTreeStatus(true, ["libs/vendored"]),
        };
        var model = new WorktreeRemovalModel(repository, new FakeGitWorktree());

        var status = model.GetStatus("C:\\repo.worktrees\\fix-login");

        await Assert.That(status.IsDirty).IsTrue();
        await Assert.That(status.DirtySubmodulePaths).IsEquivalentTo(["libs/vendored"]);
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

        public WorkingTreeStatus GetWorkingTreeStatus(string folder) => this.Status;
    }

    private sealed class FakeGitWorktree : IGitWorktree
    {
        public bool RemoveResult { get; set; }

        public string RemoveError { get; set; } = string.Empty;

        public string? LastRepoRoot { get; private set; }

        public bool TryCreate(string repoRoot, string worktreeName, string baseBranch, out string worktreePath, out string error)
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
