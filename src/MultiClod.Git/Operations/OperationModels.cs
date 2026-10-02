namespace MultiClod.Git.Operations;

/// <summary>
/// Whether the queried folder itself has pending changes (and if so, whether that's solely due to
/// submodule pointer bumps, or "real" file changes too), whether its own branch has commits not
/// yet on any remote, plus the relative paths of any submodules (recursive) that have pending
/// changes or unpushed commits of their own - a submodule's own working tree is a separate git
/// checkout, so it never shows up in its parent's own <c>git status --porcelain</c> beyond "the
/// submodule pointer moved".
/// </summary>
public readonly record struct WorkingTreeStatus(
    bool IsDirty,
    IReadOnlyList<string> DirtySubmodulePaths,
    bool IsDirtyIgnoringSubmoduleRefs,
    bool HasUnpushedCommits,
    IReadOnlyList<string> UnpushedSubmodulePaths);

/// <summary>
/// One submodule (out of <paramref name="Total"/>, recursive) about to be checked by
/// <see cref="IWorkingTreeStatusProvider.GetStatusAsync"/>. <paramref name="Index"/> is one-based.
/// </summary>
public readonly record struct WorktreeCheckProgress(string RelativePath, int Index, int Total);

/// <summary>The outcome of an operation that has no value to return beyond success.</summary>
/// <param name="Success">Whether the operation succeeded.</param>
/// <param name="Error">Empty on success; otherwise git's own message, or ours when git printed none.</param>
public sealed record GitOperationResult(bool Success, string Error)
{
    /// <summary>A successful result.</summary>
    public static GitOperationResult Ok { get; } = new(true, string.Empty);

    /// <summary>A failed result carrying <paramref name="error"/>.</summary>
    public static GitOperationResult Fail(string error) => new(false, error);
}

/// <summary>The outcome of <see cref="IWorktreeManager.CreateAsync"/>.</summary>
/// <param name="Success">Whether the worktree was created.</param>
/// <param name="WorktreePath">The created worktree's path; empty on failure.</param>
/// <param name="Error">Empty on success; otherwise git's own message, or ours when git printed none.</param>
public sealed record WorktreeCreateResult(bool Success, string WorktreePath, string Error);
