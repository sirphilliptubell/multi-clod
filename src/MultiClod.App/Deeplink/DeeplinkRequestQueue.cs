namespace MultiClod.App.Deeplink;

/// <summary>
/// Decides whether and when each incoming deeplink may proceed. Drops a link whose source is already
/// waiting or importing (two imports would extract into the same folder), and shows one trust prompt
/// at a time in arrival order. UI-free: the trust check and the prompt are supplied by MainWindow.
/// </summary>
internal sealed class DeeplinkRequestQueue
{
    private readonly object gate = new();
    private readonly HashSet<string> activeKeys = new(StringComparer.Ordinal);
    private readonly Func<TrustedServer?, bool> isTrusted;
    private readonly Func<DeeplinkSource, DeeplinkSource?, Task<bool>> prompt;
    private Task lastPrompt = Task.CompletedTask;

    /// <param name="isTrusted">Whether the user's trusted list holds the given server.</param>
    /// <param name="prompt">
    /// Asks about the first argument. The second is the source that redirected to it, or null when
    /// it came from the link itself.
    /// </param>
    public DeeplinkRequestQueue(Func<TrustedServer?, bool> isTrusted, Func<DeeplinkSource, DeeplinkSource?, Task<bool>> prompt)
    {
        this.isTrusted = isTrusted;
        this.prompt = prompt;
    }

    /// <summary>
    /// Runs <paramref name="import"/> once the source is approved, passing it the check to apply to
    /// any redirect. Completes without running it if the source is a repeat or the user declines.
    /// </summary>
    public async Task RunAsync(DeeplinkSource source, Func<Func<DeeplinkSource, Task<bool>>, Task> import)
    {
        var key = DeeplinkSourceKey.Normalize(source);
        lock (this.gate)
        {
            if (!this.activeKeys.Add(key))
            {
                return;
            }
        }

        try
        {
            if (await this.ApproveAsync(source, redirectedFrom: null))
            {
                await import(redirect => this.ApproveAsync(redirect, source));
            }
        }
        finally
        {
            lock (this.gate)
            {
                this.activeKeys.Remove(key);
            }
        }
    }

    private async Task<bool> ApproveAsync(DeeplinkSource source, DeeplinkSource? redirectedFrom)
    {
        if (this.isTrusted(source.Server))
        {
            return true;
        }

        var turn = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Task previous;
        lock (this.gate)
        {
            previous = this.lastPrompt;
            this.lastPrompt = turn.Task;
        }

        try
        {
            await previous;

            // Checked again: an earlier prompt may just have added this server to the list.
            return this.isTrusted(source.Server) || await this.prompt(source, redirectedFrom);
        }
        finally
        {
            turn.SetResult();
        }
    }
}
