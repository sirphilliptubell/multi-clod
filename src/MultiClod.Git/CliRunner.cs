using System.ComponentModel;
using System.Text;
using CliWrap;
using CliWrap.Buffered;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace MultiClod.Git;

/// <summary>Default <see cref="ICliRunner"/>, over CliWrap.</summary>
public sealed class CliRunner : ICliRunner
{
    // ERROR_FILE_NOT_FOUND - what Process.Start's Win32Exception carries when the executable is missing.
    private const int ErrorFileNotFound = 2;

    private readonly ILogger<CliRunner> logger;

    /// <summary>Initializes a new instance of <see cref="CliRunner"/>.</summary>
    public CliRunner(ILogger<CliRunner>? logger = null)
    {
        this.logger = logger ?? NullLogger<CliRunner>.Instance;
    }

    /// <inheritdoc/>
    public async Task<CliResult> RunAsync(string executable, IReadOnlyList<string> args, string workingDirectory, CancellationToken cancellationToken)
    {
        try
        {
            // Passing the token as CliWrap's forceful-cancellation token (the single-token overload)
            // is what makes a cancelled caller kill the running process instead of leaving it to
            // finish in the background.
            var buffered = await Cli.Wrap(executable)
                .WithArguments(args)
                .WithWorkingDirectory(workingDirectory)
                .WithValidation(CommandResultValidation.None)
                .ExecuteBufferedAsync(cancellationToken);

            var result = new CliResult(buffered.ExitCode, buffered.StandardOutput, buffered.StandardError);
            this.LogResult(executable, args, result);
            return result;
        }
        catch (Exception ex) when (Translate(ex, workingDirectory) is { } translated)
        {
            this.logger.LogDebug(ex, "{Executable} could not be run in {WorkingDirectory}", executable, workingDirectory);
            throw translated;
        }
    }

    /// <inheritdoc/>
    public async Task<CliResult> RunAsync(string executable, IReadOnlyList<string> args, string workingDirectory, Action<string> onOutputLine, CancellationToken cancellationToken)
    {
        var standardOutput = new StringBuilder();
        var standardError = new StringBuilder();

        // Both pipes call into the same callback and string builders, so serialize them: stdout and
        // stderr lines are delivered on different threads, and the callback (often a log-file writer)
        // must only ever see one line at a time.
        var gate = new object();

        void Forward(StringBuilder buffer, string line)
        {
            lock (gate)
            {
                buffer.AppendLine(line);
                onOutputLine(line);
            }
        }

        try
        {
            var executed = await Cli.Wrap(executable)
                .WithArguments(args)
                .WithWorkingDirectory(workingDirectory)
                .WithValidation(CommandResultValidation.None)
                .WithStandardOutputPipe(PipeTarget.ToDelegate(line => Forward(standardOutput, line)))
                .WithStandardErrorPipe(PipeTarget.ToDelegate(line => Forward(standardError, line)))
                .ExecuteAsync(cancellationToken);

            string stdOut;
            string stdErr;
            lock (gate)
            {
                stdOut = standardOutput.ToString();
                stdErr = standardError.ToString();
            }

            var result = new CliResult(executed.ExitCode, stdOut, stdErr);
            this.LogResult(executable, args, result);
            return result;
        }
        catch (Exception ex) when (Translate(ex, workingDirectory) is { } translated)
        {
            this.logger.LogDebug(ex, "{Executable} could not be run in {WorkingDirectory}", executable, workingDirectory);
            throw translated;
        }
    }

    // CliWrap surfaces both "executable missing" and "working directory missing" as a
    // Win32Exception from Process.Start (the latter with an inner "The directory name is
    // invalid"), and re-wraps the original in its own outer Win32Exception whose NativeErrorCode
    // isn't copied from the inner one. So the directory case is told apart by checking the folder
    // itself, and the missing-executable code is read off whichever of the two carries it.
    private static GitException? Translate(Exception ex, string workingDirectory)
    {
        if (ex is DirectoryNotFoundException || (ex is Win32Exception && !Directory.Exists(workingDirectory)))
        {
            return new GitWorkingDirectoryNotFoundException(workingDirectory, ex);
        }

        if (ex is Win32Exception win32
            && (win32.NativeErrorCode == ErrorFileNotFound || (win32.InnerException as Win32Exception)?.NativeErrorCode == ErrorFileNotFound))
        {
            return new GitNotFoundException(ex);
        }

        return null;
    }

    private void LogResult(string executable, IReadOnlyList<string> args, CliResult result)
    {
        this.logger.LogDebug(
            "{Executable} {Arguments} exited with {ExitCode}",
            executable,
            string.Join(' ', args),
            result.ExitCode);
    }
}
