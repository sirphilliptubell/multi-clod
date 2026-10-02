namespace MultiClod.Git.Commands;

/// <summary>Optional settings for <see cref="IGitWorktreeAdd"/>.</summary>
public sealed class GitWorktreeAddOptions
{
    /// <summary>When set, passes <c>-b {NewBranch}</c> to create that branch in the new worktree.</summary>
    public string? NewBranch { get; set; }

    /// <summary>
    /// The commit-ish to check out: the base to branch from when <see cref="NewBranch"/> is set, otherwise the
    /// existing branch to check out. When omitted git picks its default.
    /// </summary>
    public string? CommitIsh { get; set; }

    /// <summary>Receives each stdout/stderr line as git produces it. Output is still captured for failure reporting.</summary>
    public Action<string>? OnOutputLine { get; set; }
}

/// <summary>Runs <c>git worktree add</c> - creates a linked worktree.</summary>
public interface IGitWorktreeAdd
{
    /// <summary>
    /// Runs <c>git worktree add [-b {NewBranch}] {path} [{CommitIsh}]</c> from <paramref name="workingDirectory"/>
    /// (the repository's main working tree).
    /// </summary>
    Task AddAsync(string workingDirectory, string path, Action<GitWorktreeAddOptions>? configure, CancellationToken cancellationToken);
}

internal sealed class GitWorktreeAdd(ICliRunner runner) : IGitWorktreeAdd
{
    public async Task AddAsync(string workingDirectory, string path, Action<GitWorktreeAddOptions>? configure, CancellationToken cancellationToken)
    {
        var options = new GitWorktreeAddOptions();
        configure?.Invoke(options);

        List<string> args = ["worktree", "add"];
        if (options.NewBranch is not null)
        {
            args.Add("-b");
            args.Add(options.NewBranch);
        }

        args.Add(path);
        if (options.CommitIsh is not null)
        {
            args.Add(options.CommitIsh);
        }

        await GitInvoker.RunAsync(runner, workingDirectory, args, options.OnOutputLine, cancellationToken);
    }
}

/// <summary>Optional settings for <see cref="IGitWorktreeRemove"/>.</summary>
public sealed class GitWorktreeRemoveOptions
{
    /// <summary>Passes <c>--force</c>: remove the worktree even if it has uncommitted changes.</summary>
    public bool Force { get; set; }
}

/// <summary>Runs <c>git worktree remove</c> - deletes a linked worktree.</summary>
public interface IGitWorktreeRemove
{
    /// <summary>
    /// Runs <c>git worktree remove [--force] {path}</c> from <paramref name="workingDirectory"/>, which must be
    /// the repository's main working tree: git cannot remove a worktree from inside itself.
    /// </summary>
    Task RemoveAsync(string workingDirectory, string path, Action<GitWorktreeRemoveOptions>? configure, CancellationToken cancellationToken);
}

internal sealed class GitWorktreeRemove(ICliRunner runner) : IGitWorktreeRemove
{
    public async Task RemoveAsync(string workingDirectory, string path, Action<GitWorktreeRemoveOptions>? configure, CancellationToken cancellationToken)
    {
        var options = new GitWorktreeRemoveOptions();
        configure?.Invoke(options);

        List<string> args = ["worktree", "remove"];
        if (options.Force)
        {
            args.Add("--force");
        }

        args.Add(path);

        await GitInvoker.RunAsync(runner, workingDirectory, args, null, cancellationToken);
    }
}
