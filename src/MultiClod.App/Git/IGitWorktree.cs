namespace MultiClod.App.Git;

/// <summary>
/// Creates a new worktree, and the new branch it's checked out on. Seam over
/// <see cref="GitWorktreeAdapter"/> (a real git.exe process) so <see cref="WorktreeSectionModel"/>
/// can be tested against a fake instead of a real checkout.
/// </summary>
internal interface IGitWorktree
{
    bool TryCreate(string repoRoot, string worktreeName, string baseBranch, out string worktreePath, out string error);

    bool TryRemove(string repoRoot, string worktreePath, out string error);
}
