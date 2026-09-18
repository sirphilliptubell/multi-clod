using System;
using System.Collections.Generic;
using System.Threading;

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

    /// <summary>
    /// <paramref name="progress"/> is reported once per submodule (recursive) actually walked - see
    /// <see cref="WorktreeCheckProgress"/> - and <paramref name="cancellationToken"/> is checked
    /// between submodules so a delete-worktree check on a repo with many (or slow/hung) submodules
    /// can be run off the UI thread and cancelled, instead of blocking it for however long the walk
    /// takes. Either can be omitted (null / CancellationToken.None) for callers - tests, mainly -
    /// that don't care.
    /// </summary>
    WorkingTreeStatus GetWorkingTreeStatus(string folder, IProgress<WorktreeCheckProgress>? progress, CancellationToken cancellationToken);

    /// <summary>
    /// The repo's own name for Aggregate Repository pattern matching (see LEXICON.md) - parsed from
    /// its `origin` remote URL (either SSH or HTTPS form), falling back to <paramref name="folder"/>'s
    /// own folder name if there's no `origin` remote or its URL doesn't parse. Always returns
    /// something usable rather than null, since the fallback is always available.
    /// </summary>
    string GetRepositoryName(string folder);

    /// <summary>
    /// Count of submodules registered directly in <paramref name="folder"/>'s own .gitmodules (any
    /// path depth, including not-yet-initialized ones) - i.e. non-recursive, unlike
    /// <see cref="GetWorkingTreeStatus"/>'s submodule walk. Feeds the "2+ submodules" half of
    /// Aggregate Repository qualification (see LEXICON.md); the other half is
    /// <see cref="GetRepositoryName"/> matching a configured pattern.
    /// </summary>
    int GetTopLevelSubmoduleCount(string folder);
}

/// <summary>
/// Whether the queried folder itself has pending changes (and if so, whether that's solely due to
/// submodule pointer bumps, or "real" file changes too), whether its own branch has commits not
/// yet on any remote, plus the relative paths of any submodules (recursive) that have pending
/// changes or unpushed commits of their own - a submodule's own working tree is a separate git
/// checkout, so it never shows up in its parent's own `git status --porcelain` beyond "the
/// submodule pointer moved".
/// </summary>
internal readonly record struct WorkingTreeStatus(
    bool IsDirty,
    IReadOnlyList<string> DirtySubmodulePaths,
    bool IsDirtyIgnoringSubmoduleRefs,
    bool HasUnpushedCommits,
    IReadOnlyList<string> UnpushedSubmodulePaths);

/// <summary>
/// One submodule (out of <see cref="Total"/>, recursive) about to be checked by
/// <see cref="IGitRepository.GetWorkingTreeStatus"/> - MainWindow's delete-worktree flow only opens
/// its progress window on the first report, so a repo with no submodules never shows one at all.
/// </summary>
internal readonly record struct WorktreeCheckProgress(string RelativePath, int Index, int Total);
