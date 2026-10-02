namespace MultiClod.App.Git;

/// <summary>
/// Creates a new worktree, and the new branch it's checked out on. Seam over
/// <see cref="GitWorktreeAdapter"/> (a real git.exe process) so <see cref="WorktreeSectionModel"/>
/// can be tested against a fake instead of a real checkout.
/// </summary>
internal interface IGitWorktree
{
    bool TryCreate(string repoRoot, string worktreeName, string baseBranch, string repositoryName, string? worktreeRootFolder, out string worktreePath, out string error);

    /// <summary>
    /// Batch Start's worktree entry point - unlike <see cref="TryCreate"/>, the target branch
    /// isn't always brand-new: when <paramref name="toBranchExistsLocally"/> is true, the worktree
    /// checks out that existing local branch directly (no new branch is created, so
    /// <paramref name="fromBranch"/> is unused); otherwise it creates
    /// <paramref name="toBranchName"/> off <paramref name="fromBranch"/>, same as <see cref="TryCreate"/>.
    /// </summary>
    bool TryCreateFromRef(string repoRoot, string toBranchName, bool toBranchExistsLocally, string fromBranch, string repositoryName, string? worktreeRootFolder, out string worktreePath, out string error);

    bool TryRemove(string repoRoot, string worktreePath, out string error);

    /// <summary>
    /// Checks out (and initializes, if needed) every submodule recorded in <paramref name="worktreePath"/> -
    /// separate from <see cref="TryCreate"/> so a submodule failure never implies the worktree
    /// itself failed to create.
    /// </summary>
    bool TryCheckoutSubmodules(string worktreePath, bool recursive, out string error);
}
