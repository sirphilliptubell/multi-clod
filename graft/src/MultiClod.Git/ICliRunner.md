# src/MultiClod.Git/ICliRunner.cs

- ICliRunner · interface · L8-L25 — public interface ICliRunner
- RunAsync · method · L17-L17 — Task<CliResult> RunAsync(string executable, IReadOnlyList<string> args, string workingDirectory, CancellationToken cancellationToken);
- RunAsync · method · L24-L24 — Task<CliResult> RunAsync(string executable, IReadOnlyList<string> args, string workingDirectory, Action<string> onOutputLine, CancellationToken cancellationToken);
- CliResult · class · L31-L35 — public sealed record CliResult(int ExitCode, string StandardOutput, string StandardError)
- Success · variable · L34-L34 — public bool Success => this.ExitCode == 0;
