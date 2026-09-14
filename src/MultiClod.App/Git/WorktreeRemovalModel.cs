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
