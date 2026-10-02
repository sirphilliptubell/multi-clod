# src/MultiClod.Git/Tortoise/TortoiseGit.cs

- ITortoiseGitLocator · interface · L13-L20 — public interface ITortoiseGitLocator
- IsInstalledAsync · method · L16-L16 — Task<bool> IsInstalledAsync(CancellationToken cancellationToken);
- TryGetProcPathAsync · method · L19-L19 — Task<string?> TryGetProcPathAsync(CancellationToken cancellationToken);
- TortoiseGitLocator · class · L24-L49 — internal sealed class TortoiseGitLocator : ITortoiseGitLocator
- IsInstalledAsync · method · L28-L31 — public async Task<bool> IsInstalledAsync(CancellationToken cancellationToken)
- TryGetProcPathAsync · method · L33-L48 — public Task<string?> TryGetProcPathAsync(CancellationToken cancellationToken)
- TortoiseGitDiffOptions · class · L52-L54 — public sealed class TortoiseGitDiffOptions
- ITortoiseGitDiff · interface · L57-L66 — public interface ITortoiseGitDiff
- DiffAsync · method · L65-L65 — Task DiffAsync(string path, Action<TortoiseGitDiffOptions>? configure, CancellationToken cancellationToken);
- TortoiseGitDiff · class · L68-L84 — internal sealed class TortoiseGitDiff(ITortoiseGitLocator locator, IShellLauncher launcher) : ITortoiseGitDiff
- DiffAsync · method · L70-L83 — public async Task DiffAsync(string path, Action<TortoiseGitDiffOptions>? configure, CancellationToken cancellationToken)
- IShellLauncher · interface · L90-L93 — internal interface IShellLauncher
- Launch · method · L92-L92 — void Launch(string fileName, string arguments);
- ShellLauncher · class · L95-L101 — internal sealed class ShellLauncher : IShellLauncher
- Launch · method · L97-L100 — public void Launch(string fileName, string arguments)
