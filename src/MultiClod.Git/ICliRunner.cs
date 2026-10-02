namespace MultiClod.Git;

/// <summary>
/// The single seam through which this library starts a process. Exists so every command and
/// operation can be unit tested against canned output (mock this interface) without a real
/// executable or repository. Only <see cref="CliRunner"/> touches CliWrap.
/// </summary>
public interface ICliRunner
{
    /// <summary>
    /// Runs <paramref name="executable"/> with <paramref name="args"/> in <paramref name="workingDirectory"/>
    /// and buffers its output. A non-zero exit code is returned, not thrown.
    /// </summary>
    /// <exception cref="GitNotFoundException">The executable could not be started because it was not found.</exception>
    /// <exception cref="GitWorkingDirectoryNotFoundException"><paramref name="workingDirectory"/> does not exist.</exception>
    /// <exception cref="OperationCanceledException">Cancelled; the running process is terminated.</exception>
    Task<CliResult> RunAsync(string executable, IReadOnlyList<string> args, string workingDirectory, CancellationToken cancellationToken);

    /// <summary>
    /// As <see cref="RunAsync(string, IReadOnlyList{string}, string, CancellationToken)"/>, and additionally
    /// invokes <paramref name="onOutputLine"/> with each stdout/stderr line as it is produced (one line at a
    /// time, never concurrently). Output is still buffered into the returned <see cref="CliResult"/>.
    /// </summary>
    Task<CliResult> RunAsync(string executable, IReadOnlyList<string> args, string workingDirectory, Action<string> onOutputLine, CancellationToken cancellationToken);
}

/// <summary>The outcome of one process run.</summary>
/// <param name="ExitCode">The process exit code.</param>
/// <param name="StandardOutput">Everything written to stdout.</param>
/// <param name="StandardError">Everything written to stderr.</param>
public sealed record CliResult(int ExitCode, string StandardOutput, string StandardError)
{
    /// <summary>True when <see cref="ExitCode"/> is zero.</summary>
    public bool Success => this.ExitCode == 0;
}
