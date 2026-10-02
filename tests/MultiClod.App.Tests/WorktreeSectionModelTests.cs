using System;
using System.Threading;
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
        var repository = new FakeGitRepository
        {
            LocalBranches = ["main", "feature-a"],
            RemoteBranches = ["origin/main", "origin/feature-b"],
            DefaultRemoteBranch = "origin/main",
        };
        var model = new WorktreeSectionModel(repository, new FakeGitWorktree());

        var options = model.GetBranchOptions("C:\\repo");

        await Assert.That(options.Branches).IsEquivalentTo(["main", "feature-a", "origin/feature-b"]);
        await Assert.That(options.Branches[0]).IsEqualTo("main");
    }

    [Test]
    public async Task GetBranchOptions_PinsRemoteFormWhenNoLocalBranchExists()
    {
        var repository = new FakeGitRepository
        {
            LocalBranches = ["feature-a"],
            RemoteBranches = ["origin/main"],
            DefaultRemoteBranch = "origin/main",
        };
        var model = new WorktreeSectionModel(repository, new FakeGitWorktree());

        var options = model.GetBranchOptions("C:\\repo");

        await Assert.That(options.Branches[0]).IsEqualTo("origin/main");
    }

    [Test]
    public async Task GetBranchOptions_DoesNotDuplicateARemoteBranchAlreadyTrackedLocally()
    {
        var repository = new FakeGitRepository
        {
            LocalBranches = ["main"],
            RemoteBranches = ["origin/main"],
            DefaultRemoteBranch = null,
        };
        var model = new WorktreeSectionModel(repository, new FakeGitWorktree());

        var options = model.GetBranchOptions("C:\\repo");

        await Assert.That(options.Branches).IsEquivalentTo(["main"]);
    }

    [Test]
    public async Task GetBranchOptions_SortsRemainingBranchesCaseInsensitively()
    {
        var repository = new FakeGitRepository
        {
            LocalBranches = ["zeta", "Alpha", "beta"],
            RemoteBranches = [],
            DefaultRemoteBranch = null,
        };
        var model = new WorktreeSectionModel(repository, new FakeGitWorktree());

        var options = model.GetBranchOptions("C:\\repo");

        await Assert.That(options.Branches).IsEquivalentTo(["Alpha", "beta", "zeta"]);
    }

    [Test]
    public async Task GetBranchOptions_PreselectsCurrentBranchWhenPresent()
    {
        var repository = new FakeGitRepository
        {
            LocalBranches = ["main", "feature-a"],
            RemoteBranches = [],
            CurrentBranch = "feature-a",
        };
        var model = new WorktreeSectionModel(repository, new FakeGitWorktree());

        var options = model.GetBranchOptions("C:\\repo");

        await Assert.That(options.PreselectedBranch).IsEqualTo("feature-a");
    }

    [Test]
    public async Task GetBranchOptions_NoPreselectionWhenHeadIsDetached()
    {
        var repository = new FakeGitRepository
        {
            LocalBranches = ["main"],
            RemoteBranches = [],
            CurrentBranch = null,
        };
        var model = new WorktreeSectionModel(repository, new FakeGitWorktree());

        var options = model.GetBranchOptions("C:\\repo");

        await Assert.That(options.PreselectedBranch).IsNull();
    }

    [Test]
    public async Task TryDetectRepo_NotARepo_ReturnsFalse()
    {
        var model = new WorktreeSectionModel(new FakeGitRepository { IsRepo = false }, new FakeGitWorktree());

        var result = model.TryDetectRepo("C:\\not-a-repo", out var repoRoot);

        await Assert.That(result).IsFalse();
        await Assert.That(repoRoot).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task TryCreateWorktree_Success_PassesThroughWorktreePath()
    {
        var worktree = new FakeGitWorktree { CreateResult = true, WorktreePath = "C:\\repo.worktrees\\fix-login" };
        var model = new WorktreeSectionModel(new FakeGitRepository(), worktree);

        var result = model.TryCreateWorktree("C:\\repo", "fix-login", "main", worktreeRootFolder: null, out var worktreePath, out var error);

        await Assert.That(result).IsTrue();
        await Assert.That(worktreePath).IsEqualTo("C:\\repo.worktrees\\fix-login");
        await Assert.That(error).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task TryCreateWorktree_Failure_PassesThroughError()
    {
        var worktree = new FakeGitWorktree { CreateResult = false, Error = "branch already exists" };
        var model = new WorktreeSectionModel(new FakeGitRepository(), worktree);

        var result = model.TryCreateWorktree("C:\\repo", "fix-login", "main", worktreeRootFolder: null, out var worktreePath, out var error);

        await Assert.That(result).IsFalse();
        await Assert.That(worktreePath).IsEqualTo(string.Empty);
        await Assert.That(error).IsEqualTo("branch already exists");
    }

    [Test]
    public async Task TryCreateWorktree_PassesRepositoryNameAndRootFolderThrough()
    {
        var worktree = new FakeGitWorktree { CreateResult = true, WorktreePath = "C:\\wt\\my-repo.stuff" };
        var repository = new FakeGitRepository { RepositoryName = "my-repo" };
        var model = new WorktreeSectionModel(repository, worktree);

        var result = model.TryCreateWorktree("C:\\repo", "stuff", "main", worktreeRootFolder: "C:\\wt", out var worktreePath, out _);

        await Assert.That(result).IsTrue();
        await Assert.That(worktreePath).IsEqualTo("C:\\wt\\my-repo.stuff");
        await Assert.That(worktree.ReceivedRepositoryName).IsEqualTo("my-repo");
        await Assert.That(worktree.ReceivedWorktreeRootFolder).IsEqualTo("C:\\wt");
    }

    [Test]
    public async Task TryCheckoutSubmodules_Success_PassesThrough()
    {
        var worktree = new FakeGitWorktree { CheckoutSubmodulesResult = true };
        var model = new WorktreeSectionModel(new FakeGitRepository(), worktree);

        var result = model.TryCheckoutSubmodules("C:\\repo.worktrees\\fix-login", recursive: true, out var error);

        await Assert.That(result).IsTrue();
        await Assert.That(error).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task TryCheckoutSubmodules_Failure_PassesThroughError()
    {
        var worktree = new FakeGitWorktree { CheckoutSubmodulesResult = false, Error = "no submodule mapping found" };
        var model = new WorktreeSectionModel(new FakeGitRepository(), worktree);

        var result = model.TryCheckoutSubmodules("C:\\repo.worktrees\\fix-login", recursive: false, out var error);

        await Assert.That(result).IsFalse();
        await Assert.That(error).IsEqualTo("no submodule mapping found");
    }

    private sealed class FakeGitRepository : IGitRepository
    {
        public bool IsRepo { get; set; } = true;

        public IReadOnlyList<string> LocalBranches { get; set; } = [];

        public IReadOnlyList<string> RemoteBranches { get; set; } = [];

        public string? DefaultRemoteBranch { get; set; }

        public string? CurrentBranch { get; set; }

        public string RepositoryName { get; set; } = string.Empty;

        public bool TryGetRepoRoot(string folder, out string repoRoot)
        {
            repoRoot = this.IsRepo ? folder : string.Empty;
            return this.IsRepo;
        }

        public IReadOnlyList<string> GetLocalBranches(string repoRoot) => this.LocalBranches;

        public IReadOnlyList<string> GetRemoteBranches(string repoRoot) => this.RemoteBranches;

        public string? GetDefaultRemoteBranch(string repoRoot) => this.DefaultRemoteBranch;

        public string? GetCurrentBranch(string repoRoot) => this.CurrentBranch;

        public bool IsLinkedWorktree(string folder) => false;

        public string? GetMainRepoRoot(string folder) => null;

        public WorkingTreeStatus GetWorkingTreeStatus(string folder, IProgress<WorktreeCheckProgress>? progress, CancellationToken cancellationToken) => new(
            IsDirty: false,
            DirtySubmodulePaths: [],
            IsDirtyIgnoringSubmoduleRefs: false,
            HasUnpushedCommits: false,
            UnpushedSubmodulePaths: []);

        public string GetRepositoryName(string folder) => this.RepositoryName;

        public int GetTopLevelSubmoduleCount(string folder) => 0;
    }

    private sealed class FakeGitWorktree : IGitWorktree
    {
        public bool CreateResult { get; set; }

        public string WorktreePath { get; set; } = string.Empty;

        public string Error { get; set; } = string.Empty;

        public bool CheckoutSubmodulesResult { get; set; }

        public string? ReceivedRepositoryName { get; private set; }

        public string? ReceivedWorktreeRootFolder { get; private set; }

        public bool TryCreate(string repoRoot, string worktreeName, string baseBranch, string repositoryName, string? worktreeRootFolder, out string worktreePath, out string error)
        {
            this.ReceivedRepositoryName = repositoryName;
            this.ReceivedWorktreeRootFolder = worktreeRootFolder;
            worktreePath = this.CreateResult ? this.WorktreePath : string.Empty;
            error = this.CreateResult ? string.Empty : this.Error;
            return this.CreateResult;
        }

        public bool TryCreateFromRef(string repoRoot, string toBranchName, bool toBranchExistsLocally, string fromBranch, string repositoryName, string? worktreeRootFolder, out string worktreePath, out string error)
        {
            worktreePath = this.CreateResult ? this.WorktreePath : string.Empty;
            error = this.CreateResult ? string.Empty : this.Error;
            return this.CreateResult;
        }

        public bool TryRemove(string repoRoot, string worktreePath, out string error)
        {
            error = string.Empty;
            return true;
        }

        public bool TryCheckoutSubmodules(string worktreePath, bool recursive, out string error)
        {
            error = this.CheckoutSubmodulesResult ? string.Empty : this.Error;
            return this.CheckoutSubmodulesResult;
        }
    }
}
