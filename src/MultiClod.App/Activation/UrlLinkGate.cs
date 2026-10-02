namespace MultiClod.App.Activation;

/// <summary>
/// Serializes incoming links: one is handled at a time, in arrival order, and only while the UI
/// is free to show its dialogs. A link offered while a modal dialog is open (or while an earlier
/// link's flow is still running) is held until <see cref="Drain"/> finds both clear. UI-free and
/// dispatcher-free like <see cref="ActivationRequestQueue"/>: the caller is responsible for
/// calling it on the UI thread, and for calling <see cref="Drain"/> whenever a modal closes.
///
/// "Busy" spans the whole handler task rather than relying on the caller's modal flag alone,
/// because a link's flow (confirm -> download -> Batch Start) awaits non-modal work in between
/// its modal dialogs - without it a second link could start in one of those gaps.
/// </summary>
public sealed class UrlLinkGate
{
    private readonly object gate = new();
    private readonly Queue<string> pending = new();
    private readonly Func<bool> canRun;
    private readonly Func<string, Task> handler;
    private readonly Action<Exception>? onHandlerFailed;
    private bool busy;

    public UrlLinkGate(Func<bool> canRun, Func<string, Task> handler, Action<Exception>? onHandlerFailed = null)
    {
        this.canRun = canRun;
        this.handler = handler;
        this.onHandlerFailed = onHandlerFailed;
    }

    /// <summary>Queues a link and starts handling it immediately if nothing is in the way.</summary>
    public void Offer(string url)
    {
        lock (this.gate)
        {
            this.pending.Enqueue(url);
        }

        this.Drain();
    }

    /// <summary>
    /// Starts the next pending link if none is running and <c>canRun</c> allows it. Safe to call
    /// at any time - it is a no-op when there is nothing to do.
    /// </summary>
    public void Drain()
    {
        string next;
        lock (this.gate)
        {
            if (this.busy || this.pending.Count == 0 || !this.canRun())
            {
                return;
            }

            this.busy = true;
            next = this.pending.Dequeue();
        }

        _ = this.RunAsync(next);
    }

    private async Task RunAsync(string url)
    {
        try
        {
            await this.handler(url);
        }
        catch (Exception ex)
        {
            // A failing link must never wedge every later one - report it and carry on.
            this.onHandlerFailed?.Invoke(ex);
        }
        finally
        {
            lock (this.gate)
            {
                this.busy = false;
            }

            this.Drain();
        }
    }
}
