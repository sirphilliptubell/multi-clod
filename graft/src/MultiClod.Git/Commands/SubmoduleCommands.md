# src/MultiClod.Git/Commands/SubmoduleCommands.cs

- GitSubmoduleState · enum · L4-L17 — public enum GitSubmoduleState
- GitSubmoduleStatusEntry · class · L23-L23 — public sealed record GitSubmoduleStatusEntry(GitSubmoduleState State, string Commit, string Path);
- GitSubmoduleStatusOptions · class · L26-L30 — public sealed class GitSubmoduleStatusOptions
- Recursive · variable · L29-L29 — public bool Recursive { get; set; }
- IGitSubmoduleStatus · interface · L33-L37 — public interface IGitSubmoduleStatus
- StatusAsync · method · L36-L36 — Task<IReadOnlyList<GitSubmoduleStatusEntry>> StatusAsync(string workingDirectory, Action<GitSubmoduleStatusOptions>? configure, CancellationToken cancellationToken);
- GitSubmoduleStatus · class · L39-L113 — internal sealed class GitSubmoduleStatus(ICliRunner runner) : IGitSubmoduleStatus
- StatusAsync · method · L41-L64 — public async Task<IReadOnlyList<GitSubmoduleStatusEntry>> StatusAsync(string workingDirectory, Action<GitSubmoduleStatusOptions>? configure, CancellationToken cancellationToken)
- TryParse · method · L69-L112 — private static bool TryParse(string line, out GitSubmoduleStatusEntry entry)
- GitSubmoduleUpdateOptions · class · L116-L123 — public sealed class GitSubmoduleUpdateOptions
- Recursive · variable · L119-L119 — public bool Recursive { get; set; }
- OnOutputLine · variable · L122-L122 — public Action<string>? OnOutputLine { get; set; }
- IGitSubmoduleUpdate · interface · L126-L133 — public interface IGitSubmoduleUpdate
- UpdateAsync · method · L132-L132 — Task UpdateAsync(string workingDirectory, Action<GitSubmoduleUpdateOptions>? configure, CancellationToken cancellationToken);
- GitSubmoduleUpdate · class · L135-L150 — internal sealed class GitSubmoduleUpdate(ICliRunner runner) : IGitSubmoduleUpdate
- UpdateAsync · method · L137-L149 — public async Task UpdateAsync(string workingDirectory, Action<GitSubmoduleUpdateOptions>? configure, CancellationToken cancellationToken)
