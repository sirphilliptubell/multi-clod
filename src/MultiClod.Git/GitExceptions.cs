namespace MultiClod.Git;

/// <summary>Base type for every error this library raises on purpose.</summary>
public abstract class GitException : Exception
{
    /// <summary>Initializes a new instance of <see cref="GitException"/>.</summary>
    protected GitException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

/// <summary>A git command exited with a non-zero code.</summary>
public sealed class GitCommandFailedException : GitException
{
    /// <summary>Initializes a new instance of <see cref="GitCommandFailedException"/>.</summary>
    public GitCommandFailedException(IReadOnlyList<string> arguments, CliResult result)
        : base(BuildMessage(arguments, result))
    {
        this.Arguments = arguments;
        this.Result = result;
    }

    /// <summary>The arguments passed to the executable.</summary>
    public IReadOnlyList<string> Arguments { get; }

    /// <summary>The full result of the failed run.</summary>
    public CliResult Result { get; }

    /// <summary>The process exit code.</summary>
    public int ExitCode => this.Result.ExitCode;

    /// <summary>Everything the process wrote to stdout.</summary>
    public string StandardOutput => this.Result.StandardOutput;

    /// <summary>Everything the process wrote to stderr.</summary>
    public string StandardError => this.Result.StandardError;

    private static string BuildMessage(IReadOnlyList<string> arguments, CliResult result)
    {
        var detail = string.IsNullOrWhiteSpace(result.StandardError) ? string.Empty : $": {result.StandardError.Trim()}";
        return $"git {string.Join(' ', arguments)} exited with code {result.ExitCode}{detail}";
    }
}

/// <summary>The git executable could not be started because it is not installed or not on PATH.</summary>
public sealed class GitNotFoundException : GitException
{
    /// <summary>Initializes a new instance of <see cref="GitNotFoundException"/>.</summary>
    public GitNotFoundException(Exception innerException)
        : base("The executable was not found on PATH.", innerException)
    {
    }
}

/// <summary>The working directory supplied for a command does not exist.</summary>
public sealed class GitWorkingDirectoryNotFoundException : GitException
{
    /// <summary>Initializes a new instance of <see cref="GitWorkingDirectoryNotFoundException"/>.</summary>
    public GitWorkingDirectoryNotFoundException(string workingDirectory, Exception innerException)
        : base($"The working directory '{workingDirectory}' does not exist.", innerException)
    {
        this.WorkingDirectory = workingDirectory;
    }

    /// <summary>The directory that was missing.</summary>
    public string WorkingDirectory { get; }
}
