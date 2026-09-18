using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CliWrap;
using CliWrap.Buffered;

namespace MultiClod.App.Git;

/// <summary>
/// Shells out to the user's own git.exe (on PATH) rather than a git library - this app has no
/// other git dependency to justify pulling one in, and every operation GitRepository/GitWorktree
/// need is a plain command with parseable stdout. Uses CliWrap (the app-wide standard for
/// launching CLI processes) rather than raw Process/ProcessStartInfo.
/// </summary>
internal static class GitProcess
{
    internal static (int ExitCode, string StdOut, string StdErr) Run(string workingDirectory, params string[] args) =>
        Run(workingDirectory, CancellationToken.None, args);

    /// <summary>
    /// Cancellation-aware overload - <see cref="Git.GitRepositoryAdapter.GetWorkingTreeStatus"/>'s
    /// per-submodule walk is the only caller that passes a real token, so a cancelled worktree-delete
    /// check kills whichever git.exe is currently running (via CliWrap's forceful-cancellation
    /// token) instead of leaving it to finish in the background.
    /// </summary>
    internal static (int ExitCode, string StdOut, string StdErr) Run(string workingDirectory, CancellationToken cancellationToken, params string[] args)
    {
        try
        {
            // GitRepository/GitWorktree's callers are synchronous WPF event handlers, so this
            // blocks rather than propagating async up through the whole call chain. Running
            // CliWrap's async execution via Task.Run (instead of awaiting it directly on this
            // thread) means the continuation has no captured SynchronizationContext to marshal
            // back onto, so blocking on it here can't deadlock the UI thread.
            var result = Task.Run(() => Cli.Wrap("git")
                    .WithArguments(args)
                    .WithWorkingDirectory(workingDirectory)
                    .WithValidation(CommandResultValidation.None)
                    .ExecuteBufferedAsync(cancellationToken).Task)
                .GetAwaiter()
                .GetResult();

            return (result.ExitCode, result.StandardOutput, result.StandardError);
        }
        catch (Win32Exception)
        {
            // git isn't installed, or isn't on PATH - treated the same as any other failed command
            // rather than a special case, so callers only ever need to check ExitCode.
            return (-1, string.Empty, "git was not found on PATH.");
        }
    }

    /// <summary>
    /// Long-running variant for SessionProvisioningService: appends every stdout/stderr line to
    /// <paramref name="logFilePath"/> as it's produced (rather than buffering the whole output and
    /// returning it only once the process exits) so a live viewer tailing that file shows real
    /// progress, and genuinely async (no Task.Run+GetResult blocking) so a long checkout doesn't
    /// tie up a thread for the caller's whole app lifetime.
    /// </summary>
    internal static async Task<int> RunStreamingAsync(
        string workingDirectory,
        string logFilePath,
        IReadOnlyList<string> args,
        CancellationToken cancellationToken)
    {
        await using var logStream = new FileStream(logFilePath, FileMode.Create, FileAccess.Write, FileShare.Read);
        using var writer = new StreamWriter(logStream) { AutoFlush = true };
        var writeLock = new object();

        void WriteLine(string line)
        {
            lock (writeLock)
            {
                writer.WriteLine(line);
            }
        }

        try
        {
            var result = await Cli.Wrap("git")
                .WithArguments(args)
                .WithWorkingDirectory(workingDirectory)
                .WithValidation(CommandResultValidation.None)
                .WithStandardOutputPipe(PipeTarget.ToDelegate(WriteLine))
                .WithStandardErrorPipe(PipeTarget.ToDelegate(WriteLine))
                .ExecuteAsync(cancellationToken);

            return result.ExitCode;
        }
        catch (Win32Exception)
        {
            WriteLine("git was not found on PATH.");
            return -1;
        }
    }
}
