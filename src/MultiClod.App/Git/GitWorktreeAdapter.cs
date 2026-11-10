using System;
using System.IO;

namespace MultiClod.App.Git;

/// <summary>
/// Creates a new worktree, and the new branch it's checked out on, for AddSessionDialog's
/// "Create a git worktree" option.
/// </summary>
internal sealed class GitWorktreeAdapter(string? worktreesRoot = null) : IGitWorktree
{
    /// <summary>
    /// Where a new worktree folder goes. With a configured shared root, every worktree of every
    /// repo lands directly under it as "&lt;root&gt;\&lt;repo&gt;.&lt;worktreeName&gt;" (the repo name is
    /// the main repo's, even if repoRoot is itself a linked worktree, so folders stay unique across
    /// repos). Otherwise falls back to the per-repo "&lt;repo&gt;.worktrees\&lt;worktreeName&gt;" sibling.
    /// </summary>
    internal static string ResolveWorktreePath(string? sharedRoot, string repoRoot, string mainRepoRoot, string worktreeName)
    {
        if (!string.IsNullOrWhiteSpace(sharedRoot))
        {
            var repoName = Path.GetFileName(mainRepoRoot.TrimEnd('\\', '/'));
            return Path.Combine(sharedRoot, $"{repoName}.{worktreeName}");
        }

        return Path.Combine(repoRoot.TrimEnd('\\', '/') + ".worktrees", worktreeName);
    }

    /// <summary>
    /// Creates a new local branch named <paramref name="worktreeName"/> off <paramref name="baseBranch"/>
    /// (e.g. "origin/main"), checked out into a fresh worktree at a sibling folder of the repo -
    /// repoRoot "C:\git\multi-clod" with worktreeName "fix-login" becomes
    /// "C:\git\multi-clod.worktrees\fix-login", keeping every worktree out of the main repo's own
    /// working tree entirely. On failure, <paramref name="worktreePath"/> is empty and
    /// <paramref name="error"/> is git's own message (or ours, if the parent folder couldn't be
    /// created) - shown as-is in AddSessionDialog rather than re-interpreted, since git's own
    /// wording (e.g. "branch already exists") is already the clearest explanation available.
    /// </summary>
    public bool TryCreate(string repoRoot, string worktreeName, string baseBranch, out string worktreePath, out string error)
    {
        var mainRepoRoot = string.IsNullOrWhiteSpace(worktreesRoot)
            ? repoRoot
            : new GitRepositoryAdapter().GetMainRepoRoot(repoRoot) ?? repoRoot;
        worktreePath = ResolveWorktreePath(worktreesRoot, repoRoot, mainRepoRoot, worktreeName);
        var parentFolder = Path.GetDirectoryName(worktreePath)!;

        try
        {
            Directory.CreateDirectory(parentFolder);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            error = $"Could not create '{parentFolder}': {ex.Message}";
            worktreePath = string.Empty;
            return false;
        }

        var (exitCode, _, stdErr) = GitProcess.Run(repoRoot, "worktree", "add", "-b", worktreeName, worktreePath, baseBranch);
        if (exitCode != 0)
        {
            error = string.IsNullOrWhiteSpace(stdErr) ? "git worktree add failed." : stdErr.Trim();
            worktreePath = string.Empty;
            return false;
        }

        error = string.Empty;
        return true;
    }

    /// <summary>
    /// Removes a worktree for the delete-session flow's "delete the worktree too" prompt. Always
    /// forced - by the time this runs, the user has already been shown that worktree's dirty/
    /// submodule status by WorktreeRemovalModel and explicitly confirmed the deletion, so git's own
    /// dirty-worktree refusal would just be a redundant second gate on the same decision.
    /// </summary>
    public bool TryRemove(string repoRoot, string worktreePath, out string error)
    {
        var (exitCode, _, stdErr) = GitProcess.Run(repoRoot, "worktree", "remove", "--force", worktreePath);
        if (exitCode != 0)
        {
            error = string.IsNullOrWhiteSpace(stdErr) ? "git worktree remove failed." : stdErr.Trim();
            return false;
        }

        error = string.Empty;
        return true;
    }
}
