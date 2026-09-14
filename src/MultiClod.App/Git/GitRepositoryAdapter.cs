using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MultiClod.App.Git;

/// <summary>
/// Read-only git queries against a working folder, used by AddSessionDialog to populate its
/// branch select once "Create a git worktree" is checked. Every method treats "not a git
/// repository" (or git itself being unavailable) as an empty/failed result rather than throwing -
/// the dialog just leaves the branch list empty and lets GitWorktreeAdapter's own attempt surface
/// the real error if the user tries to proceed anyway.
/// </summary>
internal sealed class GitRepositoryAdapter : IGitRepository
{
    public bool TryGetRepoRoot(string folder, out string repoRoot)
    {
        repoRoot = string.Empty;

        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            return false;
        }

        var (exitCode, stdOut, _) = GitProcess.Run(folder, "rev-parse", "--show-toplevel");
        if (exitCode != 0)
        {
            return false;
        }

        // git always reports the toplevel with forward slashes, even on Windows.
        repoRoot = stdOut.Trim().Replace('/', '\\');
        return true;
    }

    public IReadOnlyList<string> GetLocalBranches(string repoRoot)
    {
        var (exitCode, stdOut, _) = GitProcess.Run(repoRoot, "branch", "--format=%(refname:short)");
        return exitCode == 0 ? SplitLines(stdOut) : [];
    }

    /// <summary>
    /// Excludes the "origin/HEAD" symbolic pointer itself - GetDefaultRemoteBranch resolves what it
    /// points at instead, so listing it separately would just offer a confusing duplicate entry
    /// alongside the real branch it aliases. Filtering has to go by the *full* ref name
    /// ("refs/remotes/origin/HEAD"): %(refname:short) collapses that particular ref down to just
    /// "origin" (the remote's own name, not "origin/HEAD"), so a short-name-only filter never
    /// matches it and "origin" leaks into the list looking like a real branch.
    /// </summary>
    public IReadOnlyList<string> GetRemoteBranches(string repoRoot)
    {
        var (exitCode, stdOut, _) = GitProcess.Run(repoRoot, "branch", "-r", "--format=%(refname)%09%(refname:short)");
        if (exitCode != 0)
        {
            return [];
        }

        var branches = new List<string>();
        foreach (var line in SplitLines(stdOut))
        {
            var parts = line.Split('\t', 2);
            if (parts.Length == 2 && !parts[0].EndsWith("/HEAD", StringComparison.Ordinal))
            {
                branches.Add(parts[1]);
            }
        }

        return branches;
    }

    /// <summary>
    /// The remote's default branch (e.g. "origin/main"), resolved from the local clone's own
    /// refs/remotes/origin/HEAD symbolic ref - no network access, so this can be stale if the
    /// remote's default branch changed since the repo was cloned/fetched. Null if unset (some
    /// clones never populate it) or there's no "origin" remote at all.
    /// </summary>
    public string? GetDefaultRemoteBranch(string repoRoot)
    {
        var (exitCode, stdOut, _) = GitProcess.Run(repoRoot, "symbolic-ref", "--short", "refs/remotes/origin/HEAD");
        return exitCode == 0 ? stdOut.Trim() : null;
    }

    /// <summary>
    /// The branch currently checked out in repoRoot (a linked worktree's own HEAD, not the main
    /// working tree's, if repoRoot is a worktree) - used to pre-fill AddSessionDialog's branch
    /// combo with the branch the folder is already on. Null when HEAD is detached (symbolic-ref
    /// fails in that case), matching GetDefaultRemoteBranch's "no answer" convention.
    /// </summary>
    public string? GetCurrentBranch(string repoRoot)
    {
        var (exitCode, stdOut, _) = GitProcess.Run(repoRoot, "symbolic-ref", "--short", "HEAD");
        return exitCode == 0 ? stdOut.Trim() : null;
    }

    /// <summary>
    /// Compares `git rev-parse --git-dir` against `--git-common-dir`: for the main working tree
    /// these are the same (both ".git"), but a linked worktree's own git-dir lives under
    /// "&lt;main repo&gt;/.git/worktrees/&lt;name&gt;" while its git-common-dir still points at the
    /// shared "&lt;main repo&gt;/.git" - so a mismatch means folder is a linked worktree. Both are
    /// resolved relative to the same cwd (folder), so comparing the raw strings is enough - no need
    /// to make either absolute first.
    /// </summary>
    public bool IsLinkedWorktree(string folder)
    {
        // Guards GitProcess.Run the same way TryGetRepoRoot does - a session's own working
        // directory can go missing out from under it (deleted outside the app, e.g. manually or by
        // another tool), and CliWrap throws DirectoryNotFoundException rather than a catchable
        // Win32Exception when WithWorkingDirectory doesn't exist.
        if (!Directory.Exists(folder))
        {
            return false;
        }

        var (gitDirExit, gitDir, _) = GitProcess.Run(folder, "rev-parse", "--git-dir");
        var (commonDirExit, commonDir, _) = GitProcess.Run(folder, "rev-parse", "--git-common-dir");
        if (gitDirExit != 0 || commonDirExit != 0)
        {
            return false;
        }

        return !string.Equals(
            gitDir.Trim().Replace('/', '\\').TrimEnd('\\'),
            commonDir.Trim().Replace('/', '\\').TrimEnd('\\'),
            StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// git-common-dir is reported relative to <paramref name="folder"/> unless it's already
    /// absolute, and is always "&lt;main repo root&gt;\.git" for a non-bare repo - stripping that
    /// trailing segment recovers the root itself, which is what `git worktree remove` needs to be
    /// run from (removing a worktree from inside itself isn't supported).
    /// </summary>
    public string? GetMainRepoRoot(string folder)
    {
        var (exitCode, stdOut, _) = GitProcess.Run(folder, "rev-parse", "--git-common-dir");
        if (exitCode != 0)
        {
            return null;
        }

        var gitCommonDir = stdOut.Trim().Replace('/', '\\');
        var absoluteGitCommonDir = Path.IsPathRooted(gitCommonDir)
            ? gitCommonDir
            : Path.GetFullPath(Path.Combine(folder, gitCommonDir));

        return absoluteGitCommonDir.EndsWith("\\.git", StringComparison.OrdinalIgnoreCase)
            ? absoluteGitCommonDir[..^"\\.git".Length]
            : absoluteGitCommonDir;
    }

    public WorkingTreeStatus GetWorkingTreeStatus(string folder)
    {
        var dirtySubmodules = new List<string>();

        var (exitCode, stdOut, _) = GitProcess.Run(folder, "submodule", "status", "--recursive");
        if (exitCode == 0)
        {
            foreach (var line in SplitLines(stdOut))
            {
                // Leading char is '-' (not initialized), '+' (checked-out commit doesn't match the
                // index), 'U' (merge conflict) or ' ' (fine) - only '-' has no working tree at all
                // to check for pending changes of its own.
                if (line.Length == 0 || line[0] == '-')
                {
                    continue;
                }

                var fields = line[1..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (fields.Length < 2)
                {
                    continue;
                }

                var relativePath = fields[1];
                if (HasPendingChanges(Path.Combine(folder, relativePath)))
                {
                    dirtySubmodules.Add(relativePath);
                }
            }
        }

        return new WorkingTreeStatus(HasPendingChanges(folder), dirtySubmodules);
    }

    private static bool HasPendingChanges(string folder)
    {
        var (exitCode, stdOut, _) = GitProcess.Run(folder, "status", "--porcelain");
        return exitCode == 0 && stdOut.Trim().Length > 0;
    }

    private static IReadOnlyList<string> SplitLines(string output)
    {
        return output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
