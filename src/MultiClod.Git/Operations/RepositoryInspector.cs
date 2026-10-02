using MultiClod.Git.Commands;

namespace MultiClod.Git.Operations;

/// <summary>
/// Read-only git queries against a working folder. Every method treats "not a git repository" (or git itself
/// being unavailable, or the folder having vanished) as an empty/null/false result rather than throwing; only
/// unexpected failures and cancellation propagate.
/// </summary>
public interface IRepositoryInspector
{
    /// <summary>The working tree root containing <paramref name="folder"/> (backslash-separated), or null if it is not in a repository.</summary>
    Task<string?> TryGetRepoRootAsync(string folder, CancellationToken cancellationToken);

    /// <summary>The local branch names; empty when <paramref name="repoRoot"/> is not a repository.</summary>
    Task<IReadOnlyList<string>> GetLocalBranchesAsync(string repoRoot, CancellationToken cancellationToken);

    /// <summary>
    /// The remote-tracking branch names (e.g. <c>origin/main</c>), excluding each remote's <c>HEAD</c> alias:
    /// <see cref="GetDefaultRemoteBranchAsync"/> resolves what that alias points at, so listing it too would
    /// offer a confusing duplicate of the real branch.
    /// </summary>
    Task<IReadOnlyList<string>> GetRemoteBranchesAsync(string repoRoot, CancellationToken cancellationToken);

    /// <summary>
    /// The remote's default branch (e.g. <c>origin/main</c>), resolved from the local clone's own
    /// <c>refs/remotes/origin/HEAD</c> - no network access, so it can be stale. Null if unset or there is no
    /// <c>origin</c> remote.
    /// </summary>
    Task<string?> GetDefaultRemoteBranchAsync(string repoRoot, CancellationToken cancellationToken);

    /// <summary>The branch checked out in <paramref name="repoRoot"/>, or null when HEAD is detached.</summary>
    Task<string?> GetCurrentBranchAsync(string repoRoot, CancellationToken cancellationToken);

    /// <summary>True when <paramref name="folder"/> is a linked worktree rather than its repository's main working tree.</summary>
    Task<bool> IsLinkedWorktreeAsync(string folder, CancellationToken cancellationToken);

    /// <summary>
    /// The main working tree's root for the repository <paramref name="folder"/> belongs to (which may itself be a
    /// linked worktree), or null if it is not in a repository. Needed because <c>git worktree remove</c> must be
    /// run from the main checkout.
    /// </summary>
    Task<string?> GetMainRepoRootAsync(string folder, CancellationToken cancellationToken);

    /// <summary>
    /// The repository's own name: the last segment of its <c>origin</c> URL (SSH, scp-style or HTTPS, without a
    /// <c>.git</c> suffix), falling back to the folder's own name. Always returns something usable.
    /// </summary>
    Task<string> GetRepositoryNameAsync(string folder, CancellationToken cancellationToken);

    /// <summary>
    /// How many submodules <paramref name="folder"/>'s own <c>.gitmodules</c> registers directly (non-recursive,
    /// including not-yet-initialized ones); 0 when it is not a repository.
    /// </summary>
    Task<int> GetTopLevelSubmoduleCountAsync(string folder, CancellationToken cancellationToken);
}

internal sealed class RepositoryInspector(
    IGitShowToplevel showToplevel,
    IGitListLocalBranches listLocalBranches,
    IGitListRemoteBranches listRemoteBranches,
    IGitSymbolicRef symbolicRef,
    IGitRevParseGitDir gitDir,
    IGitRevParseCommonDir commonDir,
    IGitRemoteGetUrl remoteGetUrl,
    IGitSubmoduleStatus submoduleStatus) : IRepositoryInspector
{
    public async Task<string?> TryGetRepoRootAsync(string folder, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(folder))
        {
            return null;
        }

        var toplevel = await GitAttempt.RunAsync(() => showToplevel.ShowToplevelAsync(folder, cancellationToken), null);

        // git always reports the toplevel with forward slashes, even on Windows.
        return toplevel?.Replace('/', '\\');
    }

    public async Task<IReadOnlyList<string>> GetLocalBranchesAsync(string repoRoot, CancellationToken cancellationToken)
    {
        return await GitAttempt.RunAsync(() => listLocalBranches.ListAsync(repoRoot, cancellationToken), []) ?? [];
    }

    public async Task<IReadOnlyList<string>> GetRemoteBranchesAsync(string repoRoot, CancellationToken cancellationToken)
    {
        var branches = await GitAttempt.RunAsync(() => listRemoteBranches.ListAsync(repoRoot, cancellationToken), []) ?? [];

        // Filtering has to go by the *full* ref name ("refs/remotes/origin/HEAD"): %(refname:short)
        // collapses that particular ref down to just "origin" (the remote's own name, not
        // "origin/HEAD"), so a short-name-only filter never matches it and "origin" leaks into the
        // list looking like a real branch.
        return branches
            .Where(branch => !branch.FullName.EndsWith("/HEAD", StringComparison.Ordinal))
            .Select(branch => branch.ShortName)
            .ToList();
    }

    public Task<string?> GetDefaultRemoteBranchAsync(string repoRoot, CancellationToken cancellationToken)
    {
        return GitAttempt.RunAsync(() => symbolicRef.ResolveAsync(repoRoot, "refs/remotes/origin/HEAD", cancellationToken), null);
    }

    public Task<string?> GetCurrentBranchAsync(string repoRoot, CancellationToken cancellationToken)
    {
        return GitAttempt.RunAsync(() => symbolicRef.ResolveAsync(repoRoot, "HEAD", cancellationToken), null);
    }

    // `git rev-parse --git-dir` against `--git-common-dir`: for the main working tree these are the
    // same (both ".git"), but a linked worktree's own git-dir lives under
    // "<main repo>/.git/worktrees/<name>" while its git-common-dir still points at the shared
    // "<main repo>/.git" - so a mismatch means the folder is a linked worktree. Both are resolved
    // relative to the same cwd (the folder), so comparing the raw strings is enough.
    public async Task<bool> IsLinkedWorktreeAsync(string folder, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(folder))
        {
            return false;
        }

        var gitDirectory = await GitAttempt.RunAsync(() => gitDir.GitDirAsync(folder, cancellationToken), null);
        var commonDirectory = await GitAttempt.RunAsync(() => commonDir.CommonDirAsync(folder, cancellationToken), null);
        if (gitDirectory is null || commonDirectory is null)
        {
            return false;
        }

        return !string.Equals(Normalize(gitDirectory), Normalize(commonDirectory), StringComparison.OrdinalIgnoreCase);

        static string Normalize(string path) => path.Trim().Replace('/', '\\').TrimEnd('\\');
    }

    // git-common-dir is reported relative to the folder unless it's already absolute, and is always
    // "<main repo root>\.git" for a non-bare repo - stripping that trailing segment recovers the
    // root itself, which is what `git worktree remove` needs to be run from (removing a worktree
    // from inside itself isn't supported).
    public async Task<string?> GetMainRepoRootAsync(string folder, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(folder))
        {
            return null;
        }

        var commonDirectory = await GitAttempt.RunAsync(() => commonDir.CommonDirAsync(folder, cancellationToken), null);
        if (commonDirectory is null)
        {
            return null;
        }

        var gitCommonDir = commonDirectory.Replace('/', '\\');
        var absoluteGitCommonDir = Path.IsPathRooted(gitCommonDir)
            ? gitCommonDir
            : Path.GetFullPath(Path.Combine(folder, gitCommonDir));

        return absoluteGitCommonDir.EndsWith("\\.git", StringComparison.OrdinalIgnoreCase)
            ? absoluteGitCommonDir[..^"\\.git".Length]
            : absoluteGitCommonDir;
    }

    public async Task<string> GetRepositoryNameAsync(string folder, CancellationToken cancellationToken)
    {
        var url = await GitAttempt.RunAsync(() => remoteGetUrl.GetUrlAsync(folder, "origin", cancellationToken), null);
        if (url is not null && TryParseRepositoryNameFromRemoteUrl(url, out var repositoryName))
        {
            return repositoryName;
        }

        return Path.GetFileName(folder.TrimEnd('\\', '/'));
    }

    public async Task<int> GetTopLevelSubmoduleCountAsync(string folder, CancellationToken cancellationToken)
    {
        var entries = await GitAttempt.RunAsync(() => submoduleStatus.StatusAsync(folder, null, cancellationToken), null);
        return entries?.Count ?? 0;
    }

    // Handles both "git@host:org/repo.git" (SSH) and "https://host/org/repo.git" (HTTPS) forms -
    // both put the repo name as the last '/'-separated segment, optionally suffixed with ".git".
    private static bool TryParseRepositoryNameFromRemoteUrl(string remoteUrl, out string repositoryName)
    {
        repositoryName = string.Empty;
        if (string.IsNullOrWhiteSpace(remoteUrl))
        {
            return false;
        }

        // Usually '/' (both SSH URL and HTTPS forms), but a scp-style SSH remote with no org
        // segment ("git@host:repo.git") has no '/' at all - falls back to the ':' before the repo
        // name in that case.
        var trimmedUrl = remoteUrl.Trim().TrimEnd('/');
        var lastSeparator = Math.Max(trimmedUrl.LastIndexOf('/'), trimmedUrl.LastIndexOf(':'));
        var lastSegment = lastSeparator < 0 ? trimmedUrl : trimmedUrl[(lastSeparator + 1)..];
        if (lastSegment.Length == 0)
        {
            return false;
        }

        repositoryName = lastSegment.EndsWith(".git", StringComparison.OrdinalIgnoreCase)
            ? lastSegment[..^".git".Length]
            : lastSegment;
        return repositoryName.Length > 0;
    }
}
