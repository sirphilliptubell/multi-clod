using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MultiClod.Git;
using MultiClod.Git.Commands;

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
/// Every await in this class' own async chain (and in the MultiClod.Git commands underneath it)
/// deliberately omits ConfigureAwait(false): Start/StartSubmoduleOnlyRetry are always called from
/// the UI thread, so leaving the ambient WPF SynchronizationContext captured means every
/// continuation - including the final Completed callback - already runs back on the UI thread
/// without this class (or MainWindow) needing any manual Dispatcher marshalling.
/// </summary>
public sealed class SessionProvisioningService(IGitWorktreeAdd worktreeAdd, IGitSubmoduleUpdate submoduleUpdate) : IDisposable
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
    /// must already be the deterministic path IWorktreeManager.ComputeWorktreePath produced -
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

        _ = this.RunPipelineAsync(
            sessionId,
            repoRoot,
            workingDirectory,
            options =>
            {
                options.NewBranch = worktreeName;
                options.CommitIsh = baseBranch;
            },
            checkoutSubmodules,
            recursive,
            logPath,
            cts.Token);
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

        void ConfigureAdd(GitWorktreeAddOptions options)
        {
            if (toBranchExistsLocally)
            {
                options.CommitIsh = toBranchName;
            }
            else
            {
                options.NewBranch = toBranchName;
                options.CommitIsh = fromBranch;
            }
        }

        _ = this.RunPipelineAsync(sessionId, repoRoot, workingDirectory, ConfigureAdd, checkoutSubmodules, recursive, logPath, cts.Token);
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
        string workingDirectory,
        Action<GitWorktreeAddOptions> configureAdd,
        bool checkoutSubmodules,
        bool recursive,
        string logPath,
        CancellationToken cancellationToken)
    {
        try
        {
            var added = await this.RunLoggedAsync(
                logPath,
                onOutputLine => worktreeAdd.AddAsync(
                    repoRoot,
                    workingDirectory,
                    options =>
                    {
                        configureAdd(options);
                        options.OnOutputLine = onOutputLine;
                    },
                    cancellationToken));

            if (!added)
            {
                this.Complete(sessionId, ProvisioningOutcome.WorktreeAddFailed);
                return;
            }

            if (checkoutSubmodules)
            {
                var submodulesUpdated = await this.RunSubmoduleUpdateAsync(workingDirectory, recursive, logPath, cancellationToken);
                if (!submodulesUpdated)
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
            var succeeded = await this.RunSubmoduleUpdateAsync(workingDirectory, recursive, logPath, cancellationToken);
            this.Complete(sessionId, succeeded ? ProvisioningOutcome.Succeeded : ProvisioningOutcome.SubmoduleCheckoutFailed);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            this.RemoveJob(sessionId);
        }
    }

    private Task<bool> RunSubmoduleUpdateAsync(string workingDirectory, bool recursive, string logPath, CancellationToken cancellationToken)
    {
        return this.RunLoggedAsync(
            logPath,
            onOutputLine => submoduleUpdate.UpdateAsync(
                workingDirectory,
                options =>
                {
                    options.Recursive = recursive;
                    options.OnOutputLine = onOutputLine;
                },
                cancellationToken));
    }

    /// <summary>
    /// Runs one git step, appending every stdout/stderr line to <paramref name="logPath"/> as it is
    /// produced (rather than only once the process exits) so a live viewer tailing that file shows
    /// real progress. The file is created fresh (truncated) for each step, so a retry - or the
    /// submodule step following the worktree step - starts from an empty log. Returns whether git
    /// succeeded; cancellation propagates so the caller can tell a cancelled job from a failed one.
    /// </summary>
    private async Task<bool> RunLoggedAsync(string logPath, Func<Action<string>, Task> runStep)
    {
        await using var logStream = new FileStream(logPath, FileMode.Create, FileAccess.Write, FileShare.Read);
        using var writer = new StreamWriter(logStream) { AutoFlush = true };

        try
        {
            // MultiClod.Git delivers lines one at a time (never concurrently), so no locking here.
            await runStep(writer.WriteLine);
            return true;
        }
        catch (GitCommandFailedException)
        {
            // git's own output - including whatever it said about the failure - is already in the log.
            return false;
        }
        catch (GitNotFoundException)
        {
            writer.WriteLine("git was not found on PATH.");
            return false;
        }
        catch (GitException ex)
        {
            writer.WriteLine(ex.Message);
            return false;
        }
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
