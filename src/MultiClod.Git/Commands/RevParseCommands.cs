namespace MultiClod.Git.Commands;

/// <summary>Runs <c>git rev-parse --show-toplevel</c> - the root of the working tree containing a folder.</summary>
public interface IGitShowToplevel
{
    /// <summary>Returns git's trimmed output. git reports the path with forward slashes, even on Windows.</summary>
    Task<string> ShowToplevelAsync(string workingDirectory, CancellationToken cancellationToken);
}

internal sealed class GitShowToplevel(ICliRunner runner) : IGitShowToplevel
{
    public async Task<string> ShowToplevelAsync(string workingDirectory, CancellationToken cancellationToken)
    {
        var result = await GitInvoker.RunAsync(runner, workingDirectory, ["rev-parse", "--show-toplevel"], null, cancellationToken);
        return result.StandardOutput.Trim();
    }
}

/// <summary>Runs <c>git rev-parse --git-dir</c> - the folder's own git directory.</summary>
public interface IGitRevParseGitDir
{
    /// <summary>Returns git's trimmed output (relative to <paramref name="workingDirectory"/> unless absolute).</summary>
    Task<string> GitDirAsync(string workingDirectory, CancellationToken cancellationToken);
}

internal sealed class GitRevParseGitDir(ICliRunner runner) : IGitRevParseGitDir
{
    public async Task<string> GitDirAsync(string workingDirectory, CancellationToken cancellationToken)
    {
        var result = await GitInvoker.RunAsync(runner, workingDirectory, ["rev-parse", "--git-dir"], null, cancellationToken);
        return result.StandardOutput.Trim();
    }
}

/// <summary>Runs <c>git rev-parse --git-common-dir</c> - the git directory shared by every worktree of a repository.</summary>
public interface IGitRevParseCommonDir
{
    /// <summary>Returns git's trimmed output (relative to <paramref name="workingDirectory"/> unless absolute).</summary>
    Task<string> CommonDirAsync(string workingDirectory, CancellationToken cancellationToken);
}

internal sealed class GitRevParseCommonDir(ICliRunner runner) : IGitRevParseCommonDir
{
    public async Task<string> CommonDirAsync(string workingDirectory, CancellationToken cancellationToken)
    {
        var result = await GitInvoker.RunAsync(runner, workingDirectory, ["rev-parse", "--git-common-dir"], null, cancellationToken);
        return result.StandardOutput.Trim();
    }
}

/// <summary>Runs <c>git rev-parse HEAD</c> - the commit the folder currently has checked out.</summary>
public interface IGitRevParseHead
{
    /// <summary>Returns the trimmed commit sha.</summary>
    Task<string> HeadAsync(string workingDirectory, CancellationToken cancellationToken);
}

internal sealed class GitRevParseHead(ICliRunner runner) : IGitRevParseHead
{
    public async Task<string> HeadAsync(string workingDirectory, CancellationToken cancellationToken)
    {
        var result = await GitInvoker.RunAsync(runner, workingDirectory, ["rev-parse", "HEAD"], null, cancellationToken);
        return result.StandardOutput.Trim();
    }
}

/// <summary>Runs <c>git symbolic-ref --short {ref}</c> - what a symbolic ref (such as <c>HEAD</c>) points at.</summary>
public interface IGitSymbolicRef
{
    /// <summary>
    /// Returns the trimmed short name <paramref name="reference"/> points at. Fails (throws) when the ref is
    /// not symbolic, e.g. <c>HEAD</c> while detached.
    /// </summary>
    Task<string> ResolveAsync(string workingDirectory, string reference, CancellationToken cancellationToken);
}

internal sealed class GitSymbolicRef(ICliRunner runner) : IGitSymbolicRef
{
    public async Task<string> ResolveAsync(string workingDirectory, string reference, CancellationToken cancellationToken)
    {
        var result = await GitInvoker.RunAsync(runner, workingDirectory, ["symbolic-ref", "--short", reference], null, cancellationToken);
        return result.StandardOutput.Trim();
    }
}
