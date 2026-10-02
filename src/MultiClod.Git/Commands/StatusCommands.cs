namespace MultiClod.Git.Commands;

/// <summary>Optional settings for <see cref="IGitStatusPorcelain"/>.</summary>
public sealed class GitStatusPorcelainOptions
{
    /// <summary>
    /// Passes <c>--ignore-submodules=all</c>, so a submodule whose checked-out commit differs from the index
    /// does not count as a change.
    /// </summary>
    public bool IgnoreSubmodules { get; set; }
}

/// <summary>Runs <c>git status --porcelain</c> - the pending changes in a working tree.</summary>
public interface IGitStatusPorcelain
{
    /// <summary>Returns one entry per changed path (git's porcelain lines, as printed); empty means a clean tree.</summary>
    Task<IReadOnlyList<string>> StatusAsync(string workingDirectory, Action<GitStatusPorcelainOptions>? configure, CancellationToken cancellationToken);
}

internal sealed class GitStatusPorcelain(ICliRunner runner) : IGitStatusPorcelain
{
    public async Task<IReadOnlyList<string>> StatusAsync(string workingDirectory, Action<GitStatusPorcelainOptions>? configure, CancellationToken cancellationToken)
    {
        var options = new GitStatusPorcelainOptions();
        configure?.Invoke(options);

        List<string> args = ["status", "--porcelain"];
        if (options.IgnoreSubmodules)
        {
            args.Add("--ignore-submodules=all");
        }

        var result = await GitInvoker.RunAsync(runner, workingDirectory, args, null, cancellationToken);

        // Not trimmed: the first two columns are the index/work-tree status and a leading space is
        // meaningful (" M path" is an unstaged modification).
        return GitInvoker.SplitLines(result.StandardOutput, trimEntries: false);
    }
}

/// <summary>Runs <c>git remote get-url {remote}</c> - the URL a remote points at.</summary>
public interface IGitRemoteGetUrl
{
    /// <summary>Returns the trimmed URL. Fails (throws) when the remote does not exist.</summary>
    Task<string> GetUrlAsync(string workingDirectory, string remote, CancellationToken cancellationToken);
}

internal sealed class GitRemoteGetUrl(ICliRunner runner) : IGitRemoteGetUrl
{
    public async Task<string> GetUrlAsync(string workingDirectory, string remote, CancellationToken cancellationToken)
    {
        var result = await GitInvoker.RunAsync(runner, workingDirectory, ["remote", "get-url", remote], null, cancellationToken);
        return result.StandardOutput.Trim();
    }
}
