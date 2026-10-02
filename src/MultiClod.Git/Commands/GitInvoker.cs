namespace MultiClod.Git.Commands;

/// <summary>Shared "run git, throw on failure" plumbing for every command.</summary>
internal static class GitInvoker
{
    internal const string Executable = "git";

    /// <summary>
    /// Runs git with <paramref name="args"/> and returns the result, throwing
    /// <see cref="GitCommandFailedException"/> on a non-zero exit. When <paramref name="onOutputLine"/> is
    /// supplied the streaming runner overload is used so lines arrive while git is still running.
    /// </summary>
    internal static async Task<CliResult> RunAsync(
        ICliRunner runner,
        string workingDirectory,
        IReadOnlyList<string> args,
        Action<string>? onOutputLine,
        CancellationToken cancellationToken)
    {
        var result = onOutputLine is null
            ? await runner.RunAsync(Executable, args, workingDirectory, cancellationToken)
            : await runner.RunAsync(Executable, args, workingDirectory, onOutputLine, cancellationToken);

        if (!result.Success)
        {
            throw new GitCommandFailedException(args, result);
        }

        return result;
    }

    /// <summary>
    /// Splits command output into non-empty lines. Entries are trimmed unless
    /// <paramref name="trimEntries"/> is false - output whose leading character is meaningful
    /// (<c>git submodule status</c>) must keep it.
    /// </summary>
    internal static IReadOnlyList<string> SplitLines(string output, bool trimEntries = true)
    {
        var options = StringSplitOptions.RemoveEmptyEntries | (trimEntries ? StringSplitOptions.TrimEntries : StringSplitOptions.None);
        var lines = output.Split('\n', options);

        if (trimEntries)
        {
            return lines;
        }

        // Without TrimEntries a CRLF leaves a trailing '\r' on every line.
        return lines
            .Select(line => line.TrimEnd('\r'))
            .Where(line => line.Length > 0)
            .ToList();
    }
}
