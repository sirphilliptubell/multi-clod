namespace MultiClod.Git.Operations;

/// <summary>Shared "expected failures become data" plumbing for operations.</summary>
internal static class GitAttempt
{
    /// <summary>
    /// Runs <paramref name="action"/>, returning <paramref name="fallback"/> for the failures this library
    /// raises on purpose (git exited non-zero, git missing, folder missing). Cancellation and anything
    /// unexpected propagate.
    /// </summary>
    internal static async Task<T?> RunAsync<T>(Func<Task<T>> action, T? fallback)
    {
        try
        {
            return await action();
        }
        catch (GitException)
        {
            return fallback;
        }
    }
}
