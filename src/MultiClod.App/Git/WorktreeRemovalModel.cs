namespace MultiClod.App.Git;

/// <summary>
/// The decision logic behind OnDelete's "delete the worktree too?" prompt - detecting whether a
/// session's working directory is a linked worktree, its dirty/submodule status, and performing
/// the actual removal - pulled out of MainWindow so it can be unit-tested against fake
/// <see cref="IGitRepository"/>/<see cref="IGitWorktree"/> implementations instead of a real
/// checkout. Mirrors <see cref="WorktreeSectionModel"/>'s split for AddSessionDialog.
/// </summary>
internal sealed class WorktreeRemovalModel(IGitRepository repository, IGitWorktree worktree)
{
    public bool IsWorktree(string folder) => repository.IsLinkedWorktree(folder);

    public WorkingTreeStatus GetStatus(string folder) => repository.GetWorkingTreeStatus(folder);

    /// <summary>
    /// Whether <paramref name="folder"/> - the worktree actually being deleted, not the main repo
    /// root - qualifies as an Aggregate Repository (see LEXICON.md): queried against the worktree's
    /// own checkout since .gitmodules is commit content and can differ from whatever the main repo
    /// currently has checked out.
    /// </summary>
    public bool IsAggregateRepository(string folder, AggregateRepositorySettings settings) =>
        settings.Enabled
        && repository.GetTopLevelSubmoduleCount(folder) >= settings.MinimumSubmoduleCount
        && AggregateRepositoryPatternMatcher.Matches(repository.GetRepositoryName(folder), settings.Patterns);

    /// <summary>
    /// Whether a worktree is safe to delete: its own branch must have no unpushed commits, no
    /// submodule (recursive) may be dirty or unpushed - all unconditional - and its own working
    /// tree must be free of "real" changes, where an Aggregate Repository gets to ignore a bare
    /// submodule-pointer bump (<see cref="WorkingTreeStatus.IsDirtyIgnoringSubmoduleRefs"/>) that a
    /// plain repo would still be blocked by (<see cref="WorkingTreeStatus.IsDirty"/>).
    /// </summary>
    public bool IsClean(WorkingTreeStatus status, bool isAggregateRepository) =>
        !(isAggregateRepository ? status.IsDirtyIgnoringSubmoduleRefs : status.IsDirty)
        && !status.HasUnpushedCommits
        && status.DirtySubmodulePaths.Count == 0
        && status.UnpushedSubmodulePaths.Count == 0;

    /// <summary>
    /// Resolves the main repo root itself (rather than requiring a caller to already have it) -
    /// OnDelete only ever has the worktree's own path (SessionNodeViewModel.WorkingDirectory), not
    /// the repo it was carved out of.
    /// </summary>
    public bool TryRemove(string worktreePath, out string error)
    {
        var repoRoot = repository.GetMainRepoRoot(worktreePath);
        if (repoRoot is null)
        {
            error = $"Could not determine the main repository for '{worktreePath}'.";
            return false;
        }

        return worktree.TryRemove(repoRoot, worktreePath, out error);
    }
}
