using MultiClod.Git.Commands;

namespace MultiClod.Git.Operations;

/// <summary>Creates and removes linked worktrees, reporting git's own failure text as data.</summary>
public interface IWorktreeManager
{
    /// <summary>
    /// The not-yet-existing path a worktree named <paramref name="worktreeName"/> will live at - public and
    /// synchronous so a caller can know a provisioning session's working directory before git has run. Sibling
    /// form (<paramref name="worktreeRootFolder"/> null/empty): repo root <c>C:\git\multi-clod</c> with name
    /// <c>fix-login</c> becomes <c>C:\git\multi-clod.worktrees\fix-login</c>. Centralized form
    /// (<paramref name="worktreeRootFolder"/> set, e.g. <c>C:\wt</c>): every repo's worktrees land side by side
    /// there, disambiguated by <paramref name="repositoryName"/> - <c>C:\wt\multi-clod.fix-login</c>.
    /// </summary>
    string ComputeWorktreePath(string repoRoot, string worktreeName, string repositoryName, string? worktreeRootFolder);

    /// <summary>
    /// Creates a new local branch named <paramref name="worktreeName"/> off <paramref name="baseBranch"/> (e.g.
    /// <c>origin/main</c>), checked out into a fresh worktree at <see cref="ComputeWorktreePath"/>, creating the
    /// parent folder first. On failure the path is empty and the error is git's own message (or ours, if the
    /// parent folder could not be created) - surfaced as-is, since git's wording (e.g. "branch already exists")
    /// is already the clearest explanation available.
    /// </summary>
    Task<WorktreeCreateResult> CreateAsync(
        string repoRoot,
        string worktreeName,
        string baseBranch,
        string repositoryName,
        string? worktreeRootFolder,
        Action<string>? onOutputLine,
        CancellationToken cancellationToken);

    /// <summary>
    /// Removes a worktree, always forced: by the time this runs the user has been shown the worktree's
    /// dirty/submodule status and confirmed, so git's own dirty-worktree refusal would be a redundant second
    /// gate on the same decision.
    /// </summary>
    Task<GitOperationResult> RemoveAsync(string repoRoot, string worktreePath, CancellationToken cancellationToken);

    /// <summary>
    /// Runs <c>git submodule update --init</c> (recursively when requested) against a freshly created worktree -
    /// <c>--init</c> because a brand-new worktree has submodule pointers recorded in its index but no submodule
    /// content on disk yet. Separate from <see cref="CreateAsync"/> so a submodule failure never implies the
    /// worktree itself failed to create.
    /// </summary>
    Task<GitOperationResult> CheckoutSubmodulesAsync(string worktreePath, bool recursive, Action<string>? onOutputLine, CancellationToken cancellationToken);
}

internal sealed class WorktreeManager(
    IGitWorktreeAdd worktreeAdd,
    IGitWorktreeRemove worktreeRemove,
    IGitSubmoduleUpdate submoduleUpdate) : IWorktreeManager
{
    public string ComputeWorktreePath(string repoRoot, string worktreeName, string repositoryName, string? worktreeRootFolder)
    {
        if (!string.IsNullOrEmpty(worktreeRootFolder))
        {
            return Path.Combine(worktreeRootFolder, $"{repositoryName}.{worktreeName}");
        }

        var trimmedRoot = repoRoot.TrimEnd('\\', '/');
        var worktreesRoot = trimmedRoot + ".worktrees";
        return Path.Combine(worktreesRoot, worktreeName);
    }

    public async Task<WorktreeCreateResult> CreateAsync(
        string repoRoot,
        string worktreeName,
        string baseBranch,
        string repositoryName,
        string? worktreeRootFolder,
        Action<string>? onOutputLine,
        CancellationToken cancellationToken)
    {
        var worktreePath = this.ComputeWorktreePath(repoRoot, worktreeName, repositoryName, worktreeRootFolder);
        var worktreesRoot = Path.GetDirectoryName(worktreePath)!;

        try
        {
            Directory.CreateDirectory(worktreesRoot);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new WorktreeCreateResult(false, string.Empty, $"Could not create '{worktreesRoot}': {ex.Message}");
        }

        try
        {
            await worktreeAdd.AddAsync(
                repoRoot,
                worktreePath,
                o =>
                {
                    o.NewBranch = worktreeName;
                    o.CommitIsh = baseBranch;
                    o.OnOutputLine = onOutputLine;
                },
                cancellationToken);
        }
        catch (GitException ex)
        {
            return new WorktreeCreateResult(false, string.Empty, DescribeFailure(ex, "git worktree add failed."));
        }

        return new WorktreeCreateResult(true, worktreePath, string.Empty);
    }

    public async Task<GitOperationResult> RemoveAsync(string repoRoot, string worktreePath, CancellationToken cancellationToken)
    {
        try
        {
            await worktreeRemove.RemoveAsync(repoRoot, worktreePath, o => o.Force = true, cancellationToken);
        }
        catch (GitException ex)
        {
            return GitOperationResult.Fail(DescribeFailure(ex, "git worktree remove failed."));
        }

        return GitOperationResult.Ok;
    }

    public async Task<GitOperationResult> CheckoutSubmodulesAsync(string worktreePath, bool recursive, Action<string>? onOutputLine, CancellationToken cancellationToken)
    {
        try
        {
            await submoduleUpdate.UpdateAsync(
                worktreePath,
                o =>
                {
                    o.Recursive = recursive;
                    o.OnOutputLine = onOutputLine;
                },
                cancellationToken);
        }
        catch (GitException ex)
        {
            return GitOperationResult.Fail(DescribeFailure(ex, "git submodule update failed."));
        }

        return GitOperationResult.Ok;
    }

    // Git's own stderr when it printed any (its wording is already the clearest explanation);
    // otherwise the exception's message (git missing, folder missing); otherwise the generic text.
    private static string DescribeFailure(GitException ex, string generic)
    {
        if (ex is GitCommandFailedException failed)
        {
            return string.IsNullOrWhiteSpace(failed.StandardError) ? generic : failed.StandardError.Trim();
        }

        return string.IsNullOrWhiteSpace(ex.Message) ? generic : ex.Message;
    }
}
