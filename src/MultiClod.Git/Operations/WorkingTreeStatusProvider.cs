using MultiClod.Git.Commands;

namespace MultiClod.Git.Operations;

/// <summary>Reports whether a working tree (and its submodules, recursively) has anything worth losing.</summary>
public interface IWorkingTreeStatusProvider
{
    /// <summary>
    /// Checks <paramref name="folder"/> and every initialized submodule beneath it. <paramref name="progress"/>
    /// is reported once per submodule walked (the total is the real count from the first report), and
    /// <paramref name="cancellationToken"/> is observed between submodules and kills the running git process, so
    /// a check on a repo with many (or slow/hung) submodules can be run off the UI thread and cancelled.
    /// </summary>
    Task<WorkingTreeStatus> GetStatusAsync(string folder, IProgress<WorktreeCheckProgress>? progress, CancellationToken cancellationToken);
}

internal sealed class WorkingTreeStatusProvider(
    IGitSubmoduleStatus submoduleStatus,
    IGitStatusPorcelain statusPorcelain,
    IGitBranchContains branchContains,
    IGitRevParseHead revParseHead) : IWorkingTreeStatusProvider
{
    public async Task<WorkingTreeStatus> GetStatusAsync(string folder, IProgress<WorktreeCheckProgress>? progress, CancellationToken cancellationToken)
    {
        var dirtySubmodules = new List<string>();
        var unpushedSubmodules = new List<string>();

        // Parsed up front (rather than checked-and-skipped inline, per entry, in the loop below) so
        // Total in each WorktreeCheckProgress report is the real submodule count from the first
        // report onward, instead of climbing as not-yet-seen entries are skipped. A submodule that
        // isn't initialized has no working tree at all to check for pending changes of its own.
        var entries = (await GitAttempt.RunAsync(
                () => submoduleStatus.StatusAsync(folder, o => o.Recursive = true, cancellationToken),
                null))
            ?.Where(entry => entry.State != GitSubmoduleState.Uninitialized)
            .ToList() ?? [];

        for (var i = 0; i < entries.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var entry = entries[i];
            progress?.Report(new WorktreeCheckProgress(entry.Path, i + 1, entries.Count));

            var submoduleFolder = Path.Combine(folder, entry.Path);

            if (await HasPendingChangesAsync(submoduleFolder, ignoreSubmodules: false, cancellationToken))
            {
                dirtySubmodules.Add(entry.Path);
            }

            if (await IsUnpushedAsync(submoduleFolder, entry.Commit, cancellationToken))
            {
                unpushedSubmodules.Add(entry.Path);
            }
        }

        cancellationToken.ThrowIfCancellationRequested();

        var headSha = await GitAttempt.RunAsync(() => revParseHead.HeadAsync(folder, cancellationToken), null);

        return new WorkingTreeStatus(
            IsDirty: await HasPendingChangesAsync(folder, ignoreSubmodules: false, cancellationToken),
            DirtySubmodulePaths: dirtySubmodules,
            IsDirtyIgnoringSubmoduleRefs: await HasPendingChangesAsync(folder, ignoreSubmodules: true, cancellationToken),
            HasUnpushedCommits: !string.IsNullOrEmpty(headSha) && await IsUnpushedAsync(folder, headSha, cancellationToken),
            UnpushedSubmodulePaths: unpushedSubmodules);
    }

    private async Task<bool> HasPendingChangesAsync(string folder, bool ignoreSubmodules, CancellationToken cancellationToken)
    {
        var lines = await GitAttempt.RunAsync(
            () => statusPorcelain.StatusAsync(folder, o => o.IgnoreSubmodules = ignoreSubmodules, cancellationToken),
            null);

        return lines is { Count: > 0 };
    }

    // True when the commit isn't reachable from any remote-tracking branch - checked via
    // `--contains` (rather than an `@{u}`/upstream comparison) so it works the same whether the
    // folder is on a proper branch or (as is normal for a submodule right after checkout) a
    // detached HEAD with no upstream to compare against. A failing query is "not unpushed": there
    // is no evidence of anything to lose.
    private async Task<bool> IsUnpushedAsync(string folder, string commit, CancellationToken cancellationToken)
    {
        var branches = await GitAttempt.RunAsync(
            () => branchContains.RemoteBranchesContainingAsync(folder, commit, cancellationToken),
            null);

        return branches is { Count: 0 };
    }
}
