using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MultiClod.Git.Operations;

namespace MultiClod.App.Git;

/// <summary>
/// The decision logic behind AddSessionDialog's "Create a git worktree" section - repo detection,
/// branch-list assembly (dedup/pinning/sorting), and worktree creation - pulled out of the Window
/// itself so it can be unit-tested against fake <see cref="IRepositoryInspector"/>/
/// <see cref="IWorktreeManager"/> implementations instead of a real checkout. Mirrors the
/// AppUpdateCoordinator/IUpdateManager seam already used for Velopack.
/// </summary>
internal sealed class WorktreeSectionModel(IRepositoryInspector repository, IWorktreeManager worktrees)
{
    /// <summary>The repository root containing <paramref name="folder"/>, or null when it isn't inside one.</summary>
    public Task<string?> TryDetectRepoAsync(string folder, CancellationToken cancellationToken = default) =>
        repository.TryGetRepoRootAsync(folder, cancellationToken);

    /// <summary>
    /// The repo's name for the centralized worktree-root-folder naming scheme (see
    /// <see cref="ComputeWorktreePath"/>) - exposed so AddSessionDialog's deferred
    /// (submodule-checkout) path can compute the same deterministic path
    /// <see cref="CreateWorktreeAsync"/> would, without a second repository reference of its own.
    /// </summary>
    public Task<string> GetRepositoryNameAsync(string repoRoot, CancellationToken cancellationToken = default) =>
        repository.GetRepositoryNameAsync(repoRoot, cancellationToken);

    public string ComputeWorktreePath(string repoRoot, string worktreeName, string repositoryName, string? worktreeRootFolder) =>
        worktrees.ComputeWorktreePath(repoRoot, worktreeName, repositoryName, worktreeRootFolder);

    /// <summary>
    /// Local branches, plus remote branches that don't already have a same-named local branch
    /// (e.g. "origin/main" is dropped once "main" is already in the local list - both would
    /// otherwise resolve to the same starting point for a new worktree, just via different refs),
    /// with the repo's default branch pinned to the top (preferring its local form when both
    /// exist) and everything else alphabetical.
    /// </summary>
    public async Task<BranchOptions> GetBranchOptionsAsync(string repoRoot, CancellationToken cancellationToken = default)
    {
        var localBranches = await repository.GetLocalBranchesAsync(repoRoot, cancellationToken);
        var remoteBranches = await repository.GetRemoteBranchesAsync(repoRoot, cancellationToken);
        var remoteOnlyBranches = remoteBranches
            .Where(remoteBranch => !localBranches.Contains(RemoteBranchShortName(remoteBranch)));

        var branches = localBranches.Concat(remoteOnlyBranches).ToList();

        var defaultBranch = await repository.GetDefaultRemoteBranchAsync(repoRoot, cancellationToken);
        var defaultLocalBranch = defaultBranch is not null ? RemoteBranchShortName(defaultBranch) : null;

        // Prefers the local form of the default branch when both exist (it's the one actually
        // left in `branches` after the remote-branch filter above), then falls back to the remote
        // form (a local branch was never created for it).
        var pinnedBranch =
            defaultLocalBranch is not null && branches.Contains(defaultLocalBranch) ? defaultLocalBranch :
            defaultBranch is not null && branches.Contains(defaultBranch) ? defaultBranch :
            null;

        var rest = branches.Where(branch => branch != pinnedBranch).OrderBy(branch => branch, StringComparer.OrdinalIgnoreCase);

        var ordered = new List<string>();
        if (pinnedBranch is not null)
        {
            ordered.Add(pinnedBranch);
        }

        ordered.AddRange(rest);

        // Pre-fills whichever branch the folder is already on - the most likely branch a user
        // adding a session from here wants to base a new worktree on. Null when HEAD is detached
        // or somehow isn't in the branch list, leaving the field blank.
        var currentBranch = await repository.GetCurrentBranchAsync(repoRoot, cancellationToken);
        var preselectedBranch = currentBranch is not null && ordered.Contains(currentBranch) ? currentBranch : null;

        return new BranchOptions(ordered, preselectedBranch);
    }

    public async Task<WorktreeCreateResult> CreateWorktreeAsync(
        string repoRoot,
        string worktreeName,
        string baseBranch,
        string? worktreeRootFolder,
        CancellationToken cancellationToken = default)
    {
        var repositoryName = await repository.GetRepositoryNameAsync(repoRoot, cancellationToken);
        return await worktrees.CreateAsync(repoRoot, worktreeName, baseBranch, repositoryName, worktreeRootFolder, null, cancellationToken);
    }

    private static string RemoteBranchShortName(string remoteBranch)
    {
        var slashIndex = remoteBranch.IndexOf('/');
        return slashIndex < 0 ? remoteBranch : remoteBranch[(slashIndex + 1)..];
    }
}

internal sealed record BranchOptions(IReadOnlyList<string> Branches, string? PreselectedBranch);
