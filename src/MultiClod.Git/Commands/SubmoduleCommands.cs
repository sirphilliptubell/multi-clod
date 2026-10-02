namespace MultiClod.Git.Commands;

/// <summary>The state <c>git submodule status</c> reports for one submodule, from the leading character of its line.</summary>
public enum GitSubmoduleState
{
    /// <summary>A leading space: the checked-out commit matches the index.</summary>
    UpToDate,

    /// <summary><c>-</c>: not initialized, so there is no working tree on disk.</summary>
    Uninitialized,

    /// <summary><c>+</c>: the checked-out commit differs from the one recorded in the index.</summary>
    CommitDiffers,

    /// <summary><c>U</c>: the submodule has merge conflicts.</summary>
    Conflicted,
}

/// <summary>One submodule line of <c>git submodule status</c>.</summary>
/// <param name="State">The state from the line's leading character.</param>
/// <param name="Commit">The commit sha (possibly abbreviated by git).</param>
/// <param name="Path">The submodule's path relative to the repository that registers it.</param>
public sealed record GitSubmoduleStatusEntry(GitSubmoduleState State, string Commit, string Path);

/// <summary>Optional settings for <see cref="IGitSubmoduleStatus"/>.</summary>
public sealed class GitSubmoduleStatusOptions
{
    /// <summary>Passes <c>--recursive</c>: include submodules of submodules.</summary>
    public bool Recursive { get; set; }
}

/// <summary>Runs <c>git submodule status</c> - the submodules registered in a repository.</summary>
public interface IGitSubmoduleStatus
{
    /// <summary>Returns one entry per submodule, including not-yet-initialized ones.</summary>
    Task<IReadOnlyList<GitSubmoduleStatusEntry>> StatusAsync(string workingDirectory, Action<GitSubmoduleStatusOptions>? configure, CancellationToken cancellationToken);
}

internal sealed class GitSubmoduleStatus(ICliRunner runner) : IGitSubmoduleStatus
{
    public async Task<IReadOnlyList<GitSubmoduleStatusEntry>> StatusAsync(string workingDirectory, Action<GitSubmoduleStatusOptions>? configure, CancellationToken cancellationToken)
    {
        var options = new GitSubmoduleStatusOptions();
        configure?.Invoke(options);

        List<string> args = ["submodule", "status"];
        if (options.Recursive)
        {
            args.Add("--recursive");
        }

        var result = await GitInvoker.RunAsync(runner, workingDirectory, args, null, cancellationToken);

        var entries = new List<GitSubmoduleStatusEntry>();
        foreach (var line in GitInvoker.SplitLines(result.StandardOutput, trimEntries: false))
        {
            if (TryParse(line, out var entry))
            {
                entries.Add(entry);
            }
        }

        return entries;
    }

    // "<state><sha> <path> (<describe>)", where the describe suffix is absent for an uninitialized
    // submodule. The path is everything between the sha and that suffix so a path containing spaces
    // survives.
    private static bool TryParse(string line, out GitSubmoduleStatusEntry entry)
    {
        entry = null!;

        var state = line[0] switch
        {
            ' ' => GitSubmoduleState.UpToDate,
            '-' => GitSubmoduleState.Uninitialized,
            '+' => GitSubmoduleState.CommitDiffers,
            'U' => GitSubmoduleState.Conflicted,
            _ => (GitSubmoduleState?)null,
        };

        if (state is null)
        {
            return false;
        }

        var rest = line[1..];
        var shaEnd = rest.IndexOf(' ');
        if (shaEnd <= 0)
        {
            return false;
        }

        var commit = rest[..shaEnd];
        var path = rest[(shaEnd + 1)..].Trim();
        if (path.EndsWith(')'))
        {
            var describeStart = path.LastIndexOf(" (", StringComparison.Ordinal);
            if (describeStart > 0)
            {
                path = path[..describeStart];
            }
        }

        if (path.Length == 0)
        {
            return false;
        }

        entry = new GitSubmoduleStatusEntry(state.Value, commit, path);
        return true;
    }
}

/// <summary>Optional settings for <see cref="IGitSubmoduleUpdate"/>.</summary>
public sealed class GitSubmoduleUpdateOptions
{
    /// <summary>Passes <c>--recursive</c>: also update submodules of submodules.</summary>
    public bool Recursive { get; set; }

    /// <summary>Receives each stdout/stderr line as git produces it. Output is still captured for failure reporting.</summary>
    public Action<string>? OnOutputLine { get; set; }
}

/// <summary>Runs <c>git submodule update --init</c> - checks out the submodules recorded in a working tree.</summary>
public interface IGitSubmoduleUpdate
{
    /// <summary>
    /// Always passes <c>--init</c>: a brand-new worktree has submodule pointers recorded in its index but no
    /// submodule content on disk yet.
    /// </summary>
    Task UpdateAsync(string workingDirectory, Action<GitSubmoduleUpdateOptions>? configure, CancellationToken cancellationToken);
}

internal sealed class GitSubmoduleUpdate(ICliRunner runner) : IGitSubmoduleUpdate
{
    public async Task UpdateAsync(string workingDirectory, Action<GitSubmoduleUpdateOptions>? configure, CancellationToken cancellationToken)
    {
        var options = new GitSubmoduleUpdateOptions();
        configure?.Invoke(options);

        List<string> args = ["submodule", "update", "--init"];
        if (options.Recursive)
        {
            args.Add("--recursive");
        }

        await GitInvoker.RunAsync(runner, workingDirectory, args, options.OnOutputLine, cancellationToken);
    }
}
