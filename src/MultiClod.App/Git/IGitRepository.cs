using System.Collections.Generic;

namespace MultiClod.App.Git;

/// <summary>
/// Read-only git queries against a working folder. Seam over <see cref="GitRepositoryAdapter"/>
/// (a real git.exe process) so <see cref="WorktreeSectionModel"/> can be tested against a fake
/// instead of a real checkout.
/// </summary>
internal interface IGitRepository
{
    bool TryGetRepoRoot(string folder, out string repoRoot);

    IReadOnlyList<string> GetLocalBranches(string repoRoot);

    IReadOnlyList<string> GetRemoteBranches(string repoRoot);

    string? GetDefaultRemoteBranch(string repoRoot);

    string? GetCurrentBranch(string repoRoot);

    /// <summary>
    /// True when <paramref name="folder"/> is a linked worktree (i.e. not the main working tree of
    /// its repository) - used by the delete-session flow to decide whether to offer removing it.
    /// </summary>
    bool IsLinkedWorktree(string folder);

    /// <summary>
    /// The main working tree's root for the repository <paramref name="folder"/> belongs to (which
    /// may itself be a linked worktree) - needed because `git worktree remove` must be run against
    /// the main checkout, not the worktree being removed.
    /// </summary>
    string? GetMainRepoRoot(string folder);

    WorkingTreeStatus GetWorkingTreeStatus(string folder);
}

/// <summary>
/// Whether the queried folder itself has pending changes, plus the relative paths of any
/// submodules (recursive) that have pending changes of their own - a submodule's own working tree
/// is a separate git checkout, so it never shows up in its parent's own `git status --porcelain`
/// beyond "the submodule pointer moved".
/// </summary>
internal readonly record struct WorkingTreeStatus(bool IsDirty, IReadOnlyList<string> DirtySubmodulePaths);
