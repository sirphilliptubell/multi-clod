using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MultiClod.App.Git;
using MultiClod.Git.Operations;

namespace MultiClod.App.BatchStart;

/// <summary>
/// The decision logic behind the Batch Start grid - resolves each row's effective directory and
/// (when it's a git repo and the global "use worktrees" toggle is on) its effective from/to
/// branches, mirroring WorktreeSectionModel's role for AddSessionDialog but across many rows at
/// once. Caches repo/branch detection by resolved directory so an N-row batch sharing one default
/// directory only shells out to git once, not once per row.
/// </summary>
internal sealed class BatchStartPlanningModel(IRepositoryInspector repository, IWorktreeManager worktrees)
{
    private readonly WorktreeSectionModel worktreeSectionModel = new(repository, worktrees);
    private readonly Dictionary<string, (bool IsRepo, string? RepoRoot)> repoDetectionCache = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, BranchOptions> branchOptionsCache = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, IReadOnlyList<string>> localBranchesCache = new(StringComparer.OrdinalIgnoreCase);

    internal async Task RevalidateRowAsync(BatchStartRowViewModel row, string defaultDirectory, bool useWorktrees, CancellationToken cancellationToken = default)
    {
        var resolvedDirectory = row.Directory.Length > 0 ? row.Directory : defaultDirectory;
        row.ResolvedDirectory = resolvedDirectory;
        row.DirectoryExists = resolvedDirectory.Length > 0 && Directory.Exists(resolvedDirectory);

        if (!row.DirectoryExists)
        {
            row.IsGitRepo = false;
            row.RepoRoot = null;
            row.WillCreateWorktree = false;
            row.FromBranchError = null;
            return;
        }

        if (!this.repoDetectionCache.TryGetValue(resolvedDirectory, out var cached))
        {
            var repoRoot = await repository.TryGetRepoRootAsync(resolvedDirectory, cancellationToken);
            cached = (repoRoot is not null, repoRoot);
            this.repoDetectionCache[resolvedDirectory] = cached;
        }

        row.IsGitRepo = cached.IsRepo;
        row.RepoRoot = cached.RepoRoot;
        row.WillCreateWorktree = cached.IsRepo && useWorktrees;

        if (!row.WillCreateWorktree || row.RepoRoot is not { } repoRootForBranches)
        {
            row.EffectiveFromBranch = string.Empty;
            row.EffectiveToBranch = string.Empty;
            row.ToBranchExistsLocally = false;
            row.FromBranchError = null;
            row.AvailableBranches = [];
            return;
        }

        var branchOptions = await this.GetBranchOptionsCachedAsync(repoRootForBranches, cancellationToken);
        row.AvailableBranches = branchOptions.Branches;
        var fromBranch = row.FromBranch.Length > 0 ? row.FromBranch : branchOptions.PreselectedBranch ?? string.Empty;
        row.EffectiveFromBranch = fromBranch;
        row.EffectiveToBranch = row.ToBranch.Length > 0 ? row.ToBranch : fromBranch;

        var localBranches = await this.GetLocalBranchesCachedAsync(repoRootForBranches, cancellationToken);
        row.ToBranchExistsLocally = localBranches.Contains(row.EffectiveToBranch, StringComparer.Ordinal);

        row.FromBranchError = row.FromBranch.Length > 0 && !branchOptions.Branches.Contains(row.FromBranch)
            ? $"\"{row.SessionName}\": From Branch \"{row.FromBranch}\" does not exist."
            : null;
    }

    internal async Task RevalidateAllAsync(IEnumerable<BatchStartRowViewModel> rows, string defaultDirectory, bool useWorktrees, CancellationToken cancellationToken = default)
    {
        this.repoDetectionCache.Clear();
        this.branchOptionsCache.Clear();
        this.localBranchesCache.Clear();

        // Snapshotted so rows added/removed while earlier rows are awaiting can't invalidate the
        // enumeration; sequential (not parallel) so rows sharing a directory hit the caches above
        // after the first one instead of all racing to populate them.
        foreach (var row in rows.ToList())
        {
            await this.RevalidateRowAsync(row, defaultDirectory, useWorktrees, cancellationToken);
        }
    }

    /// <summary>
    /// Rows whose resolved directory is non-empty but doesn't exist on disk yet, and won't get a
    /// worktree - what "Create {x} directories" counts/creates. A worktree-destined row's path is
    /// created by `git worktree add` itself, so it's excluded here; a row with no resolved
    /// directory at all (blank cell, no default set) is a stronger error the checkbox can't fix,
    /// so it's excluded too.
    /// </summary>
    internal int CountMissingDirectories(IEnumerable<BatchStartRowViewModel> rows) =>
        rows.Count(row => row.HasResolvedDirectory && !row.DirectoryExists && !row.WillCreateWorktree);

    internal IReadOnlyList<string> GetInvalidFromBranchErrors(IEnumerable<BatchStartRowViewModel> rows) =>
        rows.Select(row => row.FromBranchError).OfType<string>().ToList();

    internal async Task<IReadOnlyList<string>> GetBranchesForRepoAsync(string repoRoot, CancellationToken cancellationToken = default) =>
        (await this.GetBranchOptionsCachedAsync(repoRoot, cancellationToken)).Branches;

    private async Task<BranchOptions> GetBranchOptionsCachedAsync(string repoRoot, CancellationToken cancellationToken)
    {
        if (!this.branchOptionsCache.TryGetValue(repoRoot, out var options))
        {
            options = await this.worktreeSectionModel.GetBranchOptionsAsync(repoRoot, cancellationToken);
            this.branchOptionsCache[repoRoot] = options;
        }

        return options;
    }

    private async Task<IReadOnlyList<string>> GetLocalBranchesCachedAsync(string repoRoot, CancellationToken cancellationToken)
    {
        if (!this.localBranchesCache.TryGetValue(repoRoot, out var branches))
        {
            branches = await repository.GetLocalBranchesAsync(repoRoot, cancellationToken);
            this.localBranchesCache[repoRoot] = branches;
        }

        return branches;
    }
}
