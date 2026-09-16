namespace MultiClod.App.Provisioning;

/// <summary>
/// What AddSessionDialog collected from the user, before any git command has run - see its class
/// remarks. WorkingDirectory is always populated: either the plain folder the user chose (no
/// worktree), or the worktree's deterministic not-yet-existing path (GitWorktreeAdapter.
/// ComputeWorktreePath) when a worktree was requested, so callers never need to branch on which
/// case they're in just to know where the session will live.
/// </summary>
public sealed record AddSessionIntent(
    string SessionName,
    string WorkingDirectory,
    string? RepoRoot,
    string? WorktreeName,
    string? BaseBranch,
    bool CheckoutSubmodules,
    bool CheckoutSubmodulesRecursively)
{
    public bool CreatesWorktree => this.RepoRoot is not null;
}
