using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MultiClod.App.Git;

namespace MultiClod.App.Provisioning;

public enum ProvisioningOutcome
{
    Succeeded,
    WorktreeAddFailed,
    SubmoduleCheckoutFailed,
}

/// <summary>
/// App-lifetime-scoped (owned by MainWindow, alongside SessionCostMonitorService) home for the
/// `git worktree add` -> `git submodule update` pipeline AddSessionDialog used to run synchronously
/// on the UI thread. Deliberately outlives both the dialog and any log-viewer window watching its
/// output: closing either must never stop a job, only Dispose (app shutdown) or an explicit Cancel
/// (session deleted mid-Provisioning) does. Does not attempt to survive the app itself closing -
/// Dispose cancels every in-flight job, which CliWrap turns into killing the underlying git.exe -
/// see SessionTreeController.Load for how a job that died that way (rather than via Dispose here)
/// is recognized and surfaced on the next launch.
///
/// Every await in this class' own async chain (and in GitProcess.RunStreamingAsync underneath it)
/// deliberately omits ConfigureAwait(false): Start/StartSubmoduleOnlyRetry are always called from
/// the UI thread, so leaving the ambient WPF SynchronizationContext captured means every
/// continuation - including the final Completed callback - already runs back on the UI thread
/// without this class (or MainWindow) needing any manual Dispatcher marshalling.
/// </summary>
public sealed class SessionProvisioningService : IDisposable
{
    private readonly object gate = new();
    private readonly Dictionary<Guid, CancellationTokenSource> jobs = new();
    private bool disposed;

    // sessionId rather than the SessionNodeViewModel itself, so a caller that already removed the
    // node from the tree (Cancel, via Delete) can't accidentally resurrect stale UI state through
    // a lingering reference - see MainWindow.OnDelete.
    public event Action<Guid, ProvisioningOutcome>? Completed;

    /// <summary>
    /// Kicks off the whole pipeline for a brand-new worktree. <paramref name="workingDirectory"/>
    /// must already be the deterministic path GitWorktreeAdapter.ComputeWorktreePath produced -
    /// this method only ever runs git against it, never computes or creates it itself.
    /// </summary>
    public void Start(
        Guid sessionId,
        string repoRoot,
        string worktreeName,
        string baseBranch,
        string workingDirectory,
        bool checkoutSubmodules,
        bool recursive,
        string logPath)
    {
        var cts = this.RegisterJob(sessionId);
        if (cts is null)
        {
            return;
        }

        _ = this.RunPipelineAsync(sessionId, repoRoot, ["worktree", "add", "-b", worktreeName, workingDirectory, baseBranch], workingDirectory, checkoutSubmodules, recursive, logPath, cts.Token);
    }

    /// <summary>
    /// Batch Start's worktree entry point - unlike <see cref="Start"/>, the target branch isn't
    /// always brand-new: when <paramref name="toBranchExistsLocally"/> is true, the worktree checks
    /// out that existing local branch directly (`fromBranch` unused); otherwise it creates
    /// <paramref name="toBranchName"/> off <paramref name="fromBranch"/>, same as <see cref="Start"/>.
    /// </summary>
    public void StartFromRef(
        Guid sessionId,
        string repoRoot,
        string toBranchName,
        bool toBranchExistsLocally,
        string fromBranch,
        string workingDirectory,
        bool checkoutSubmodules,
        bool recursive,
        string logPath)
    {
        var cts = this.RegisterJob(sessionId);
        if (cts is null)
        {
            return;
        }

        var worktreeAddArgs = toBranchExistsLocally
            ? new[] { "worktree", "add", workingDirectory, toBranchName }
            : new[] { "worktree", "add", "-b", toBranchName, workingDirectory, fromBranch };

        _ = this.RunPipelineAsync(sessionId, repoRoot, worktreeAddArgs, workingDirectory, checkoutSubmodules, recursive, logPath, cts.Token);
    }

    /// <summary>
    /// "Retry Submodule Checkout" - the worktree already exists (this is only offered for the
    /// SubmoduleCheckoutFailed warning, never after a worktree-add failure), so this re-runs just
    /// `git submodule update`, reusing the same log path (overwritten fresh for this attempt).
    /// </summary>
    public void StartSubmoduleOnlyRetry(Guid sessionId, string workingDirectory, bool recursive, string logPath)
    {
        var cts = this.RegisterJob(sessionId);
        if (cts is null)
        {
            return;
        }

        _ = this.RunSubmoduleOnlyAsync(sessionId, workingDirectory, recursive, logPath, cts.Token);
    }

    /// <summary>
    /// Used by MainWindow.OnDelete when deleting a still-Provisioning session - cancellation turns
    /// into CliWrap killing the underlying git.exe, and the cancelled RunAsync task's finally block
    /// removes the job without raising Completed (the caller already knows it cancelled this one).
    /// </summary>
    public void Cancel(Guid sessionId)
    {
        CancellationTokenSource? cts;
        lock (this.gate)
        {
            this.jobs.Remove(sessionId, out cts);
        }

        cts?.Cancel();
    }

    public bool IsProvisioning(Guid sessionId)
    {
        lock (this.gate)
        {
            return this.jobs.ContainsKey(sessionId);
        }
    }

    public void Dispose()
    {
        List<CancellationTokenSource> toCancel;
        lock (this.gate)
        {
            if (this.disposed)
            {
                return;
            }

            this.disposed = true;
            toCancel = new List<CancellationTokenSource>(this.jobs.Values);
            this.jobs.Clear();
        }

        foreach (var cts in toCancel)
        {
            cts.Cancel();
        }
    }

    private CancellationTokenSource? RegisterJob(Guid sessionId)
    {
        lock (this.gate)
        {
            if (this.disposed)
            {
                return null;
            }

            // A retry replaces whatever job (there shouldn't be one still running - the warning
            // state this is offered from means the previous job already finished) is tracked for
            // this session id.
            var cts = new CancellationTokenSource();
            this.jobs[sessionId] = cts;
            return cts;
        }
    }

    private async Task RunPipelineAsync(
        Guid sessionId,
        string repoRoot,
        string[] worktreeAddArgs,
        string workingDirectory,
        bool checkoutSubmodules,
        bool recursive,
        string logPath,
        CancellationToken cancellationToken)
    {
        try
        {
            var addExitCode = await GitProcess.RunStreamingAsync(repoRoot, logPath, worktreeAddArgs, cancellationToken);

            if (addExitCode != 0)
            {
                this.Complete(sessionId, ProvisioningOutcome.WorktreeAddFailed);
                return;
            }

            if (checkoutSubmodules)
            {
                var submoduleExitCode = await this.RunSubmoduleUpdateAsync(workingDirectory, recursive, logPath, cancellationToken);
                if (submoduleExitCode != 0)
                {
                    this.Complete(sessionId, ProvisioningOutcome.SubmoduleCheckoutFailed);
                    return;
                }
            }

            this.Complete(sessionId, ProvisioningOutcome.Succeeded);
        }
        catch (OperationCanceledException)
        {
            // Cancel() is the only caller of cts.Cancel() - it already knows this job is gone and
            // has its own cleanup (partial worktree/log deletion), so no Completed event here.
        }
        finally
        {
            this.RemoveJob(sessionId);
        }
    }

    private async Task RunSubmoduleOnlyAsync(Guid sessionId, string workingDirectory, bool recursive, string logPath, CancellationToken cancellationToken)
    {
        try
        {
            var exitCode = await this.RunSubmoduleUpdateAsync(workingDirectory, recursive, logPath, cancellationToken);
            this.Complete(sessionId, exitCode == 0 ? ProvisioningOutcome.Succeeded : ProvisioningOutcome.SubmoduleCheckoutFailed);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            this.RemoveJob(sessionId);
        }
    }

    private Task<int> RunSubmoduleUpdateAsync(string workingDirectory, bool recursive, string logPath, CancellationToken cancellationToken)
    {
        var args = recursive
            ? new[] { "submodule", "update", "--init", "--recursive" }
            : new[] { "submodule", "update", "--init" };

        return GitProcess.RunStreamingAsync(workingDirectory, logPath, args, cancellationToken);
    }

    private void RemoveJob(Guid sessionId)
    {
        lock (this.gate)
        {
            this.jobs.Remove(sessionId);
        }
    }

    private void Complete(Guid sessionId, ProvisioningOutcome outcome)
    {
        this.Completed?.Invoke(sessionId, outcome);
    }
}
