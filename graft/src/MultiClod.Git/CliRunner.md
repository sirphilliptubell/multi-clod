# src/MultiClod.Git/CliRunner.cs

- CliRunner · class · L11-L127 — public sealed class CliRunner : ICliRunner
- CliRunner · method · L19-L22 — public CliRunner(ILogger<CliRunner>? logger = null)
- RunAsync · method · L25-L47 — public async Task<CliResult> RunAsync(string executable, IReadOnlyList<string> args, string workingDirectory, CancellationToken cancellationToken)
- RunAsync · method · L50-L96 — public async Task<CliResult> RunAsync(string executable, IReadOnlyList<string> args, string workingDirectory, Action<string> onOutputLine, CancellationToken cancellationToken)
- Translate · method · L103-L117 — private static GitException? Translate(Exception ex, string workingDirectory)
- LogResult · method · L119-L126 — private void LogResult(string executable, IReadOnlyList<string> args, CliResult result)
