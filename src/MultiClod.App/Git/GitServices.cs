using Microsoft.Extensions.DependencyInjection;
using MultiClod.Git.Commands;
using MultiClod.Git.Operations;
using MultiClod.Git.Tortoise;

namespace MultiClod.App.Git;

/// <summary>
/// The MultiClod.Git services the app's hand-wired objects need, resolved from a service provider
/// that exists only for this purpose - there is no app-wide container, so the rest of the app only
/// ever sees these interfaces (never the provider), which keeps it trivial to fold into a real
/// container later and lets tests hand the same consumers mocks.
/// </summary>
internal sealed class GitServices : IDisposable
{
    private readonly ServiceProvider provider;

    private GitServices(ServiceProvider provider)
    {
        this.provider = provider;
    }

    public IRepositoryInspector Repository => this.provider.GetRequiredService<IRepositoryInspector>();

    public IWorkingTreeStatusProvider WorkingTreeStatus => this.provider.GetRequiredService<IWorkingTreeStatusProvider>();

    public IWorktreeManager Worktrees => this.provider.GetRequiredService<IWorktreeManager>();

    public IGitWorktreeAdd WorktreeAdd => this.provider.GetRequiredService<IGitWorktreeAdd>();

    public IGitSubmoduleUpdate SubmoduleUpdate => this.provider.GetRequiredService<IGitSubmoduleUpdate>();

    public ITortoiseGitLocator TortoiseLocator => this.provider.GetRequiredService<ITortoiseGitLocator>();

    public ITortoiseGitDiff TortoiseDiff => this.provider.GetRequiredService<ITortoiseGitDiff>();

    public static GitServices CreateDefault()
    {
        var services = new ServiceCollection().AddMultiClodGit();
        return new GitServices(services.BuildServiceProvider());
    }

    public void Dispose()
    {
        this.provider.Dispose();
    }
}
