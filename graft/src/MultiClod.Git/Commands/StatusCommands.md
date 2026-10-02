# src/MultiClod.Git/Commands/StatusCommands.cs

- GitStatusPorcelainOptions · class · L4-L11 — public sealed class GitStatusPorcelainOptions
- IgnoreSubmodules · variable · L10-L10 — public bool IgnoreSubmodules { get; set; }
- IGitStatusPorcelain · interface · L14-L18 — public interface IGitStatusPorcelain
- StatusAsync · method · L17-L17 — Task<IReadOnlyList<string>> StatusAsync(string workingDirectory, Action<GitStatusPorcelainOptions>? configure, CancellationToken cancellationToken);
- GitStatusPorcelain · class · L20-L39 — internal sealed class GitStatusPorcelain(ICliRunner runner) : IGitStatusPorcelain
- StatusAsync · method · L22-L38 — public async Task<IReadOnlyList<string>> StatusAsync(string workingDirectory, Action<GitStatusPorcelainOptions>? configure, CancellationToken cancellationToken)
- IGitRemoteGetUrl · interface · L42-L46 — public interface IGitRemoteGetUrl
- GetUrlAsync · method · L45-L45 — Task<string> GetUrlAsync(string workingDirectory, string remote, CancellationToken cancellationToken);
- GitRemoteGetUrl · class · L48-L55 — internal sealed class GitRemoteGetUrl(ICliRunner runner) : IGitRemoteGetUrl
- GetUrlAsync · method · L50-L54 — public async Task<string> GetUrlAsync(string workingDirectory, string remote, CancellationToken cancellationToken)
