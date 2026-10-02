namespace MultiClod.App.Git;

/// <summary>
/// Creates a new worktree, and the new branch it's checked out on. Seam over
/// <see cref="GitWorktreeAdapter"/> (a real git.exe process) so <see cref="WorktreeSectionModel"/>
/// can be tested against a fake instead of a real checkout.
/// </summary>
internal interface IGitWorktree
{
    bool TryCreate(string repoRoot, string worktreeName, string baseBranch, string repositoryName, string? worktreeRootFolder, out string worktreePath, out string error);

    bool TryRemove(string repoRoot, string worktreePath, out string error);

    /// <summary>
    /// Checks out (and initializes, if needed) every submodule recorded in <paramref name="worktreePath"/> -
    /// separate from <see cref="TryCreate"/> so a submodule failure never implies the worktree
    /// itself failed to create.
    /// </summary>
    bool TryCheckoutSubmodules(string worktreePath, bool recursive, out string error);
}
