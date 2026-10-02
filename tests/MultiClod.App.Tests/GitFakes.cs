using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MultiClod.Git.Operations;

namespace MultiClod.App.Tests;

// Stateful, property-configured fakes of the MultiClod.Git operations, shared by the model tests so
// each suite configures only what it cares about. Cancellation tokens are accepted and ignored.

internal sealed class FakeRepositoryInspector : IRepositoryInspector
{
    // A folder counts as a repository when it is listed here or IsRepo is set - the batch tests
    // care about which folders are repos, the section tests only about "is there one at all".
    public HashSet<string> RepoFolders { get; } = new(StringComparer.OrdinalIgnoreCase);

    public bool IsRepo { get; set; }

    public IReadOnlyList<string> LocalBranches { get; set; } = [];

    public IReadOnlyList<string> RemoteBranches { get; set; } = [];

    public string? DefaultRemoteBranch { get; set; }

    public string? CurrentBranch { get; set; }

    public bool LinkedWorktree { get; set; }

    public string? MainRepoRoot { get; set; }

    public string RepositoryName { get; set; } = string.Empty;

    public int TopLevelSubmoduleCount { get; set; }

    public Task<string?> TryGetRepoRootAsync(string folder, CancellationToken cancellationToken) =>
        Task.FromResult<string?>(this.IsRepo || this.RepoFolders.Contains(folder) ? folder : null);

    public Task<IReadOnlyList<string>> GetLocalBranchesAsync(string repoRoot, CancellationToken cancellationToken) =>
        Task.FromResult(this.LocalBranches);

    public Task<IReadOnlyList<string>> GetRemoteBranchesAsync(string repoRoot, CancellationToken cancellationToken) =>
        Task.FromResult(this.RemoteBranches);

    public Task<string?> GetDefaultRemoteBranchAsync(string repoRoot, CancellationToken cancellationToken) =>
        Task.FromResult(this.DefaultRemoteBranch);

    public Task<string?> GetCurrentBranchAsync(string repoRoot, CancellationToken cancellationToken) =>
        Task.FromResult(this.CurrentBranch);

    public Task<bool> IsLinkedWorktreeAsync(string folder, CancellationToken cancellationToken) =>
        Task.FromResult(this.LinkedWorktree);

    public Task<string?> GetMainRepoRootAsync(string folder, CancellationToken cancellationToken) =>
        Task.FromResult(this.MainRepoRoot);

    public Task<string> GetRepositoryNameAsync(string folder, CancellationToken cancellationToken) =>
        Task.FromResult(this.RepositoryName);

    public Task<int> GetTopLevelSubmoduleCountAsync(string folder, CancellationToken cancellationToken) =>
        Task.FromResult(this.TopLevelSubmoduleCount);
}

internal sealed class FakeWorkingTreeStatusProvider : IWorkingTreeStatusProvider
{
    public WorkingTreeStatus Status { get; set; }

    public Task<WorkingTreeStatus> GetStatusAsync(string folder, IProgress<WorktreeCheckProgress>? progress, CancellationToken cancellationToken) =>
        Task.FromResult(this.Status);
}

internal sealed class FakeWorktreeManager : IWorktreeManager
{
    public bool CreateResult { get; set; }

    public string WorktreePath { get; set; } = string.Empty;

    public string Error { get; set; } = string.Empty;

    public bool RemoveResult { get; set; }

    public string RemoveError { get; set; } = string.Empty;

    public bool CheckoutSubmodulesResult { get; set; }

    public string? ReceivedRepositoryName { get; private set; }

    public string? ReceivedWorktreeRootFolder { get; private set; }

    public string? LastRepoRoot { get; private set; }

    // Same path convention as the real manager, so path assertions in the model tests hold
    // without the fake hard-coding results.
    public string ComputeWorktreePath(string repoRoot, string worktreeName, string repositoryName, string? worktreeRootFolder)
    {
        if (!string.IsNullOrEmpty(worktreeRootFolder))
        {
            return Path.Combine(worktreeRootFolder, $"{repositoryName}.{worktreeName}");
        }

        return Path.Combine(repoRoot.TrimEnd('\\', '/') + ".worktrees", worktreeName);
    }

    public Task<WorktreeCreateResult> CreateAsync(
        string repoRoot,
        string worktreeName,
        string baseBranch,
        string repositoryName,
        string? worktreeRootFolder,
        Action<string>? onOutputLine,
        CancellationToken cancellationToken)
    {
        this.ReceivedRepositoryName = repositoryName;
        this.ReceivedWorktreeRootFolder = worktreeRootFolder;
        return Task.FromResult(this.CreateResult
            ? new WorktreeCreateResult(true, this.WorktreePath, string.Empty)
            : new WorktreeCreateResult(false, string.Empty, this.Error));
    }

    public Task<GitOperationResult> RemoveAsync(string repoRoot, string worktreePath, CancellationToken cancellationToken)
    {
        this.LastRepoRoot = repoRoot;
        return Task.FromResult(this.RemoveResult ? GitOperationResult.Ok : GitOperationResult.Fail(this.RemoveError));
    }

    public Task<GitOperationResult> CheckoutSubmodulesAsync(string worktreePath, bool recursive, Action<string>? onOutputLine, CancellationToken cancellationToken) =>
        Task.FromResult(this.CheckoutSubmodulesResult ? GitOperationResult.Ok : GitOperationResult.Fail(this.Error));
}
