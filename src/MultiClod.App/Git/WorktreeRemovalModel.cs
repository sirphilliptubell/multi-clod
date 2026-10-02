using System;
using System.Threading;
using System.Threading.Tasks;
using MultiClod.Git.Operations;

namespace MultiClod.App.Git;

/// <summary>
/// The decision logic behind OnDelete's "delete the worktree too?" prompt - detecting whether a
/// session's working directory is a linked worktree, its dirty/submodule status, and performing
/// the actual removal - pulled out of MainWindow so it can be unit-tested against fake
/// <see cref="IRepositoryInspector"/>/<see cref="IWorkingTreeStatusProvider"/>/
/// <see cref="IWorktreeManager"/> implementations instead of a real checkout. Mirrors
/// <see cref="WorktreeSectionModel"/>'s split for AddSessionDialog.
///
/// Every git query is genuinely asynchronous (MultiClod.Git never blocks a thread), so callers
/// await these directly instead of pushing the model onto a background thread.
/// </summary>
internal sealed class WorktreeRemovalModel(
    IRepositoryInspector repository,
    IWorkingTreeStatusProvider workingTreeStatus,
    IWorktreeManager worktrees)
{
    public Task<bool> IsWorktreeAsync(string folder, CancellationToken cancellationToken = default) =>
        repository.IsLinkedWorktreeAsync(folder, cancellationToken);

    public Task<WorkingTreeStatus> GetStatusAsync(string folder, IProgress<WorktreeCheckProgress>? progress = null, CancellationToken cancellationToken = default) =>
        workingTreeStatus.GetStatusAsync(folder, progress, cancellationToken);

    /// <summary>
    /// The full "is this worth prompting about, and would deleting it right now be safe" check
    /// OnDelete needs before it can show (or skip, per AppSettings.AutoDeleteCleanWorktrees)
    /// WorktreeDeletionDialog - null when <paramref name="folder"/> isn't a linked worktree at all,
    /// meaning OnDelete should just delete the session normally with no worktree prompt.
    /// </summary>
    public async Task<WorktreeDeletionCheck?> CheckAsync(
        string folder,
        AggregateRepositorySettings aggregateSettings,
        IProgress<WorktreeCheckProgress>? progress,
        CancellationToken cancellationToken)
    {
        if (!await this.IsWorktreeAsync(folder, cancellationToken))
        {
            return null;
        }

        var status = await this.GetStatusAsync(folder, progress, cancellationToken);
        var isAggregateRepository = await this.IsAggregateRepositoryAsync(folder, aggregateSettings, cancellationToken);
        var isClean = this.IsClean(status, isAggregateRepository);

        return new WorktreeDeletionCheck(status, isAggregateRepository, isClean);
    }

    /// <summary>
    /// Whether <paramref name="folder"/> - the worktree actually being deleted, not the main repo
    /// root - qualifies as an Aggregate Repository (see LEXICON.md): queried against the worktree's
    /// own checkout since .gitmodules is commit content and can differ from whatever the main repo
    /// currently has checked out.
    /// </summary>
    public async Task<bool> IsAggregateRepositoryAsync(string folder, AggregateRepositorySettings settings, CancellationToken cancellationToken = default)
    {
        if (!settings.Enabled)
        {
            return false;
        }

        // Ordered cheapest-and-most-selective first, as before: the submodule count gates the
        // (separate git call) repository-name lookup.
        if (await repository.GetTopLevelSubmoduleCountAsync(folder, cancellationToken) < settings.MinimumSubmoduleCount)
        {
            return false;
        }

        return AggregateRepositoryPatternMatcher.Matches(await repository.GetRepositoryNameAsync(folder, cancellationToken), settings.Patterns);
    }

    /// <summary>
    /// Whether a worktree is safe to delete: its own branch must have no unpushed commits, no
    /// submodule (recursive) may be dirty or unpushed - all unconditional - and its own working
    /// tree must be free of "real" changes, where an Aggregate Repository gets to ignore a bare
    /// submodule-pointer bump (<see cref="WorkingTreeStatus.IsDirtyIgnoringSubmoduleRefs"/>) that a
    /// plain repo would still be blocked by (<see cref="WorkingTreeStatus.IsDirty"/>).
    /// </summary>
    public bool IsClean(WorkingTreeStatus status, bool isAggregateRepository) =>
        !(isAggregateRepository ? status.IsDirtyIgnoringSubmoduleRefs : status.IsDirty)
        && !status.HasUnpushedCommits
        && status.DirtySubmodulePaths.Count == 0
        && status.UnpushedSubmodulePaths.Count == 0;

    /// <summary>
    /// Resolves the main repo root itself (rather than requiring a caller to already have it) -
    /// OnDelete only ever has the worktree's own path (SessionNodeViewModel.WorkingDirectory), not
    /// the repo it was carved out of.
    /// </summary>
    public async Task<GitOperationResult> RemoveAsync(string worktreePath, CancellationToken cancellationToken = default)
    {
        var repoRoot = await repository.GetMainRepoRootAsync(worktreePath, cancellationToken);
        if (repoRoot is null)
        {
            return GitOperationResult.Fail($"Could not determine the main repository for '{worktreePath}'.");
        }

        return await worktrees.RemoveAsync(repoRoot, worktreePath, cancellationToken);
    }
}

/// <summary>
/// Result of <see cref="WorktreeRemovalModel.CheckAsync"/> - everything OnDelete/WorktreeDeletionDialog
/// need about a worktree once it's confirmed to actually be one.
/// </summary>
internal readonly record struct WorktreeDeletionCheck(WorkingTreeStatus Status, bool IsAggregateRepository, bool IsClean);
