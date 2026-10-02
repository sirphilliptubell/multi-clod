using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MultiClod.App.Git;

namespace MultiClod.App.BatchStart;

/// <summary>
/// The decision logic behind the Batch Start grid - resolves each row's effective directory and
/// (when it's a git repo and the global "use worktrees" toggle is on) its effective from/to
/// branches, mirroring WorktreeSectionModel's role for AddSessionDialog but across many rows at
/// once. Caches repo/branch detection by resolved directory so an N-row batch sharing one default
/// directory only shells out to git once, not once per row.
/// </summary>
internal sealed class BatchStartPlanningModel(IGitRepository repository, IGitWorktree worktree)
{
    private readonly WorktreeSectionModel worktreeSectionModel = new(repository, worktree);
    private readonly Dictionary<string, (bool IsRepo, string? RepoRoot)> repoDetectionCache = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, BranchOptions> branchOptionsCache = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, IReadOnlyList<string>> localBranchesCache = new(StringComparer.OrdinalIgnoreCase);

    internal void RevalidateRow(BatchStartRowViewModel row, string defaultDirectory, bool useWorktrees)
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
            var isRepo = repository.TryGetRepoRoot(resolvedDirectory, out var repoRoot);
            cached = (isRepo, isRepo ? repoRoot : null);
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

        var branchOptions = this.GetBranchOptionsCached(repoRootForBranches);
        row.AvailableBranches = branchOptions.Branches;
        var fromBranch = row.FromBranch.Length > 0 ? row.FromBranch : branchOptions.PreselectedBranch ?? string.Empty;
        row.EffectiveFromBranch = fromBranch;
        row.EffectiveToBranch = row.ToBranch.Length > 0 ? row.ToBranch : fromBranch;

        var localBranches = this.GetLocalBranchesCached(repoRootForBranches);
        row.ToBranchExistsLocally = localBranches.Contains(row.EffectiveToBranch, StringComparer.Ordinal);

        row.FromBranchError = row.FromBranch.Length > 0 && !branchOptions.Branches.Contains(row.FromBranch)
            ? $"\"{row.SessionName}\": From Branch \"{row.FromBranch}\" does not exist."
            : null;
    }

    internal void RevalidateAll(IEnumerable<BatchStartRowViewModel> rows, string defaultDirectory, bool useWorktrees)
    {
        this.repoDetectionCache.Clear();
        this.branchOptionsCache.Clear();
        this.localBranchesCache.Clear();
        foreach (var row in rows)
        {
            this.RevalidateRow(row, defaultDirectory, useWorktrees);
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

    internal IReadOnlyList<string> GetBranchesForRepo(string repoRoot) => this.GetBranchOptionsCached(repoRoot).Branches;

    private BranchOptions GetBranchOptionsCached(string repoRoot)
    {
        if (!this.branchOptionsCache.TryGetValue(repoRoot, out var options))
        {
            options = this.worktreeSectionModel.GetBranchOptions(repoRoot);
            this.branchOptionsCache[repoRoot] = options;
        }

        return options;
    }

    private IReadOnlyList<string> GetLocalBranchesCached(string repoRoot)
    {
        if (!this.localBranchesCache.TryGetValue(repoRoot, out var branches))
        {
            branches = repository.GetLocalBranches(repoRoot);
            this.localBranchesCache[repoRoot] = branches;
        }

        return branches;
    }
}
