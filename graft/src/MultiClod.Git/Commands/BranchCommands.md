# src/MultiClod.Git/Commands/BranchCommands.cs

- IGitListLocalBranches · interface · L4-L8 — public interface IGitListLocalBranches
- ListAsync · method · L7-L7 — Task<IReadOnlyList<string>> ListAsync(string workingDirectory, CancellationToken cancellationToken);
- GitListLocalBranches · class · L10-L17 — internal sealed class GitListLocalBranches(ICliRunner runner) : IGitListLocalBranches
- ListAsync · method · L12-L16 — public async Task<IReadOnlyList<string>> ListAsync(string workingDirectory, CancellationToken cancellationToken)
- GitRemoteBranch · class · L22-L22 — public sealed record GitRemoteBranch(string FullName, string ShortName);
- IGitListRemoteBranches · interface · L25-L33 — public interface IGitListRemoteBranches
- ListAsync · method · L32-L32 — Task<IReadOnlyList<GitRemoteBranch>> ListAsync(string workingDirectory, CancellationToken cancellationToken);
- GitListRemoteBranches · class · L35-L53 — internal sealed class GitListRemoteBranches(ICliRunner runner) : IGitListRemoteBranches
- ListAsync · method · L37-L52 — public async Task<IReadOnlyList<GitRemoteBranch>> ListAsync(string workingDirectory, CancellationToken cancellationToken)
- IGitBranchContains · interface · L56-L63 — public interface IGitBranchContains
- RemoteBranchesContainingAsync · method · L62-L62 — Task<IReadOnlyList<string>> RemoteBranchesContainingAsync(string workingDirectory, string commit, CancellationToken cancellationToken);
- GitBranchContains · class · L65-L72 — internal sealed class GitBranchContains(ICliRunner runner) : IGitBranchContains
- RemoteBranchesContainingAsync · method · L67-L71 — public async Task<IReadOnlyList<string>> RemoteBranchesContainingAsync(string workingDirectory, string commit, CancellationToken cancellationToken)
