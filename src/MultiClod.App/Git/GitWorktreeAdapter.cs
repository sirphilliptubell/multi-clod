using System;
using System.IO;

namespace MultiClod.App.Git;

/// <summary>
/// Creates a new worktree, and the new branch it's checked out on, for AddSessionDialog's
/// "Create a git worktree" option.
/// </summary>
internal sealed class GitWorktreeAdapter : IGitWorktree
{
    /// <summary>
    /// The not-yet-existing path a worktree named <paramref name="worktreeName"/> will live at -
    /// factored out of <see cref="TryCreate"/> so SessionProvisioningService can know a
    /// Provisioning session's WorkingDirectory up front, before `git worktree add` has actually
    /// run (or even started). Sibling-folder form (<paramref name="worktreeRootFolder"/> null/
    /// empty): repoRoot "C:\git\multi-clod" with worktreeName "fix-login" becomes
    /// "C:\git\multi-clod.worktrees\fix-login". Centralized form (<paramref name="worktreeRootFolder"/>
    /// set, e.g. "C:\wt"): every repo's worktrees land side by side there instead, disambiguated by
    /// <paramref name="repositoryName"/> - "C:\wt\multi-clod.fix-login".
    /// </summary>
    public static string ComputeWorktreePath(string repoRoot, string worktreeName, string repositoryName, string? worktreeRootFolder)
    {
        if (!string.IsNullOrEmpty(worktreeRootFolder))
        {
            return Path.Combine(worktreeRootFolder, $"{repositoryName}.{worktreeName}");
        }

        var trimmedRoot = repoRoot.TrimEnd('\\', '/');
        var worktreesRoot = trimmedRoot + ".worktrees";
        return Path.Combine(worktreesRoot, worktreeName);
    }

    /// <summary>
    /// Creates a new local branch named <paramref name="worktreeName"/> off <paramref name="baseBranch"/>
    /// (e.g. "origin/main"), checked out into a fresh worktree at the path
    /// <see cref="ComputeWorktreePath"/> computes for the same arguments. On failure,
    /// <paramref name="worktreePath"/> is empty and <paramref name="error"/> is git's own message
    /// (or ours, if the parent folder couldn't be created) - shown as-is in AddSessionDialog
    /// rather than re-interpreted, since git's own wording (e.g. "branch already exists") is
    /// already the clearest explanation available.
    /// </summary>
    public bool TryCreate(string repoRoot, string worktreeName, string baseBranch, string repositoryName, string? worktreeRootFolder, out string worktreePath, out string error) =>
        this.TryAddWorktree(repoRoot, worktreeName, repositoryName, worktreeRootFolder, ["worktree", "add", "-b", worktreeName], baseBranch, out worktreePath, out error);

    public bool TryCreateFromRef(string repoRoot, string toBranchName, bool toBranchExistsLocally, string fromBranch, string repositoryName, string? worktreeRootFolder, out string worktreePath, out string error)
    {
        // Reusing an existing local branch checks it out directly (no -b, no base ref needed);
        // creating a new one needs -b plus fromBranch as the trailing base-ref arg.
        var worktreeAddArgsPrefix = toBranchExistsLocally ? new[] { "worktree", "add" } : new[] { "worktree", "add", "-b", toBranchName };
        var trailingRef = toBranchExistsLocally ? toBranchName : fromBranch;

        return this.TryAddWorktree(repoRoot, toBranchName, repositoryName, worktreeRootFolder, worktreeAddArgsPrefix, trailingRef, out worktreePath, out error);
    }

    /// <summary>
    /// Shared by <see cref="TryCreate"/> and <see cref="TryCreateFromRef"/> - both compute the same
    /// deterministic path, create its parent folder, then run `git worktree add` with whichever
    /// args/trailing ref the caller already decided on (new branch via -b, or an existing one
    /// checked out directly).
    /// </summary>
    private bool TryAddWorktree(string repoRoot, string worktreeName, string repositoryName, string? worktreeRootFolder, string[] worktreeAddArgsPrefix, string trailingRef, out string worktreePath, out string error)
    {
        worktreePath = ComputeWorktreePath(repoRoot, worktreeName, repositoryName, worktreeRootFolder);
        var worktreesRoot = Path.GetDirectoryName(worktreePath)!;

        try
        {
            Directory.CreateDirectory(worktreesRoot);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            error = $"Could not create '{worktreesRoot}': {ex.Message}";
            worktreePath = string.Empty;
            return false;
        }

        var (exitCode, _, stdErr) = GitProcess.Run(repoRoot, [.. worktreeAddArgsPrefix, worktreePath, trailingRef]);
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

    /// <summary>
    /// Runs `git submodule update --init` (or `--init --recursive`) against the freshly created
    /// worktree - `--init` because a brand-new worktree has submodule pointers recorded in its
    /// index but no submodule content checked out on disk yet.
    /// </summary>
    public bool TryCheckoutSubmodules(string worktreePath, bool recursive, out string error)
    {
        var args = recursive
            ? new[] { "submodule", "update", "--init", "--recursive" }
            : new[] { "submodule", "update", "--init" };

        var (exitCode, _, stdErr) = GitProcess.Run(worktreePath, args);
        if (exitCode != 0)
        {
            error = string.IsNullOrWhiteSpace(stdErr) ? "git submodule update failed." : stdErr.Trim();
            return false;
        }

        error = string.Empty;
        return true;
    }
}
