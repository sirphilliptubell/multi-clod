# src/MultiClod.App/Git/GitServices.cs

- GitServices · class · L14-L47 — internal sealed class GitServices : IDisposable
- GitServices · method · L18-L21 — private GitServices(ServiceProvider provider)
- Repository · variable · L23-L23 — public IRepositoryInspector Repository => this.provider.GetRequiredService<IRepositoryInspector>();
- WorkingTreeStatus · variable · L25-L25 — public IWorkingTreeStatusProvider WorkingTreeStatus => this.provider.GetRequiredService<IWorkingTreeStatusProvider>();
- Worktrees · variable · L27-L27 — public IWorktreeManager Worktrees => this.provider.GetRequiredService<IWorktreeManager>();
- WorktreeAdd · variable · L29-L29 — public IGitWorktreeAdd WorktreeAdd => this.provider.GetRequiredService<IGitWorktreeAdd>();
- SubmoduleUpdate · variable · L31-L31 — public IGitSubmoduleUpdate SubmoduleUpdate => this.provider.GetRequiredService<IGitSubmoduleUpdate>();
- TortoiseLocator · variable · L33-L33 — public ITortoiseGitLocator TortoiseLocator => this.provider.GetRequiredService<ITortoiseGitLocator>();
- TortoiseDiff · variable · L35-L35 — public ITortoiseGitDiff TortoiseDiff => this.provider.GetRequiredService<ITortoiseGitDiff>();
- CreateDefault · method · L37-L41 — public static GitServices CreateDefault()
- Dispose · method · L43-L46 — public void Dispose()
