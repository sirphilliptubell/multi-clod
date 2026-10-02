namespace MultiClod.Git.Commands;

/// <summary>Runs <c>git branch --format=%(refname:short)</c> - the local branches.</summary>
public interface IGitListLocalBranches
{
    /// <summary>Returns the branch names, one per output line.</summary>
    Task<IReadOnlyList<string>> ListAsync(string workingDirectory, CancellationToken cancellationToken);
}

internal sealed class GitListLocalBranches(ICliRunner runner) : IGitListLocalBranches
{
    public async Task<IReadOnlyList<string>> ListAsync(string workingDirectory, CancellationToken cancellationToken)
    {
        var result = await GitInvoker.RunAsync(runner, workingDirectory, ["branch", "--format=%(refname:short)"], null, cancellationToken);
        return GitInvoker.SplitLines(result.StandardOutput);
    }
}

/// <summary>One remote-tracking ref: its full name and its short name.</summary>
/// <param name="FullName">E.g. <c>refs/remotes/origin/main</c>.</param>
/// <param name="ShortName">E.g. <c>origin/main</c>. For a remote's <c>HEAD</c> alias git collapses this to just the remote name.</param>
public sealed record GitRemoteBranch(string FullName, string ShortName);

/// <summary>Runs <c>git branch -r --format=%(refname)%09%(refname:short)</c> - the remote-tracking branches.</summary>
public interface IGitListRemoteBranches
{
    /// <summary>
    /// Returns every remote-tracking ref, including each remote's <c>HEAD</c> alias (callers that want only
    /// real branches filter on <see cref="GitRemoteBranch.FullName"/>: the short name of that alias is just the
    /// remote's own name and cannot be recognized).
    /// </summary>
    Task<IReadOnlyList<GitRemoteBranch>> ListAsync(string workingDirectory, CancellationToken cancellationToken);
}

internal sealed class GitListRemoteBranches(ICliRunner runner) : IGitListRemoteBranches
{
    public async Task<IReadOnlyList<GitRemoteBranch>> ListAsync(string workingDirectory, CancellationToken cancellationToken)
    {
        var result = await GitInvoker.RunAsync(runner, workingDirectory, ["branch", "-r", "--format=%(refname)%09%(refname:short)"], null, cancellationToken);

        var branches = new List<GitRemoteBranch>();
        foreach (var line in GitInvoker.SplitLines(result.StandardOutput))
        {
            var parts = line.Split('\t', 2);
            if (parts.Length == 2)
            {
                branches.Add(new GitRemoteBranch(parts[0], parts[1]));
            }
        }

        return branches;
    }
}

/// <summary>Runs <c>git branch -r --contains {commit}</c> - the remote-tracking branches that include a commit.</summary>
public interface IGitBranchContains
{
    /// <summary>
    /// Returns the remote-tracking branch names containing <paramref name="commit"/>; empty means the commit
    /// has not been pushed to any remote.
    /// </summary>
    Task<IReadOnlyList<string>> RemoteBranchesContainingAsync(string workingDirectory, string commit, CancellationToken cancellationToken);
}

internal sealed class GitBranchContains(ICliRunner runner) : IGitBranchContains
{
    public async Task<IReadOnlyList<string>> RemoteBranchesContainingAsync(string workingDirectory, string commit, CancellationToken cancellationToken)
    {
        var result = await GitInvoker.RunAsync(runner, workingDirectory, ["branch", "-r", "--contains", commit], null, cancellationToken);
        return GitInvoker.SplitLines(result.StandardOutput);
    }
}
