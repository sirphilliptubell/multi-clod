# src/MultiClod.Git/GitExceptions.cs

- GitException · class · L4-L11 — public abstract class GitException : Exception
- GitException · method · L7-L10 — protected GitException(string message, Exception? innerException = null)
- GitCommandFailedException · class · L14-L44 — public sealed class GitCommandFailedException : GitException
- GitCommandFailedException · method · L17-L22 — public GitCommandFailedException(IReadOnlyList<string> arguments, CliResult result)
- Arguments · variable · L25-L25 — public IReadOnlyList<string> Arguments { get; }
- Result · variable · L28-L28 — public CliResult Result { get; }
- ExitCode · variable · L31-L31 — public int ExitCode => this.Result.ExitCode;
- StandardOutput · variable · L34-L34 — public string StandardOutput => this.Result.StandardOutput;
- StandardError · variable · L37-L37 — public string StandardError => this.Result.StandardError;
- BuildMessage · method · L39-L43 — private static string BuildMessage(IReadOnlyList<string> arguments, CliResult result)
- GitNotFoundException · class · L47-L54 — public sealed class GitNotFoundException : GitException
- GitNotFoundException · method · L50-L53 — public GitNotFoundException(Exception innerException)
- GitWorkingDirectoryNotFoundException · class · L57-L68 — public sealed class GitWorkingDirectoryNotFoundException : GitException
- GitWorkingDirectoryNotFoundException · method · L60-L64 — public GitWorkingDirectoryNotFoundException(string workingDirectory, Exception innerException)
- WorkingDirectory · variable · L67-L67 — public string WorkingDirectory { get; }
