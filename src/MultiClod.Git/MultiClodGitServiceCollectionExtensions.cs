using Microsoft.Extensions.DependencyInjection.Extensions;
using MultiClod.Git;
using MultiClod.Git.Commands;
using MultiClod.Git.Operations;
using MultiClod.Git.Tortoise;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registration for the MultiClod.Git library.</summary>
public static class MultiClodGitServiceCollectionExtensions
{
    /// <summary>
    /// Adds the process runner, every git command and operation, and the TortoiseGit integration. Idempotent:
    /// each service is registered once however many times this is called. Registrations are explicit (no
    /// assembly scanning) so the library needs nothing beyond the Microsoft DI abstractions.
    /// </summary>
    public static IServiceCollection AddMultiClodGit(this IServiceCollection services)
    {
        services.TryAddSingleton<ICliRunner, CliRunner>();

        services.TryAddSingleton<IGitShowToplevel, GitShowToplevel>();
        services.TryAddSingleton<IGitRevParseGitDir, GitRevParseGitDir>();
        services.TryAddSingleton<IGitRevParseCommonDir, GitRevParseCommonDir>();
        services.TryAddSingleton<IGitRevParseHead, GitRevParseHead>();
        services.TryAddSingleton<IGitSymbolicRef, GitSymbolicRef>();
        services.TryAddSingleton<IGitListLocalBranches, GitListLocalBranches>();
        services.TryAddSingleton<IGitListRemoteBranches, GitListRemoteBranches>();
        services.TryAddSingleton<IGitBranchContains, GitBranchContains>();
        services.TryAddSingleton<IGitStatusPorcelain, GitStatusPorcelain>();
        services.TryAddSingleton<IGitRemoteGetUrl, GitRemoteGetUrl>();
        services.TryAddSingleton<IGitSubmoduleStatus, GitSubmoduleStatus>();
        services.TryAddSingleton<IGitSubmoduleUpdate, GitSubmoduleUpdate>();
        services.TryAddSingleton<IGitWorktreeAdd, GitWorktreeAdd>();
        services.TryAddSingleton<IGitWorktreeRemove, GitWorktreeRemove>();

        services.TryAddSingleton<IRepositoryInspector, RepositoryInspector>();
        services.TryAddSingleton<IWorkingTreeStatusProvider, WorkingTreeStatusProvider>();
        services.TryAddSingleton<IWorktreeManager, WorktreeManager>();

        services.TryAddSingleton<ITortoiseGitLocator, TortoiseGitLocator>();
        services.TryAddSingleton<IShellLauncher, ShellLauncher>();
        services.TryAddSingleton<ITortoiseGitDiff, TortoiseGitDiff>();

        return services;
    }
}
