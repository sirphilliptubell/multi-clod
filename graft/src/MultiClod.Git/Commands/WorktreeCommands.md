# src/MultiClod.Git/Commands/WorktreeCommands.cs

- GitWorktreeAddOptions · class · L4-L17 — public sealed class GitWorktreeAddOptions
- NewBranch · variable · L7-L7 — public string? NewBranch { get; set; }
- CommitIsh · variable · L13-L13 — public string? CommitIsh { get; set; }
- OnOutputLine · variable · L16-L16 — public Action<string>? OnOutputLine { get; set; }
- IGitWorktreeAdd · interface · L20-L27 — public interface IGitWorktreeAdd
- AddAsync · method · L26-L26 — Task AddAsync(string workingDirectory, string path, Action<GitWorktreeAddOptions>? configure, CancellationToken cancellationToken);
- GitWorktreeAdd · class · L29-L51 — internal sealed class GitWorktreeAdd(ICliRunner runner) : IGitWorktreeAdd
- AddAsync · method · L31-L50 — public async Task AddAsync(string workingDirectory, string path, Action<GitWorktreeAddOptions>? configure, CancellationToken cancellationToken)
- GitWorktreeRemoveOptions · class · L54-L58 — public sealed class GitWorktreeRemoveOptions
- Force · variable · L57-L57 — public bool Force { get; set; }
- IGitWorktreeRemove · interface · L61-L68 — public interface IGitWorktreeRemove
- RemoveAsync · method · L67-L67 — Task RemoveAsync(string workingDirectory, string path, Action<GitWorktreeRemoveOptions>? configure, CancellationToken cancellationToken);
- GitWorktreeRemove · class · L70-L87 — internal sealed class GitWorktreeRemove(ICliRunner runner) : IGitWorktreeRemove
- RemoveAsync · method · L72-L86 — public async Task RemoveAsync(string workingDirectory, string path, Action<GitWorktreeRemoveOptions>? configure, CancellationToken cancellationToken)
