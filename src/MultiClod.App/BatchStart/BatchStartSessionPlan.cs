namespace MultiClod.App.BatchStart;

/// <summary>
/// One row's finalized, validated intent once "Start Sessions" is clicked - MainWindow.OnBatchStart
/// does the actual session creation/launch from these, mirroring how AddSessionDialog.Intent keeps
/// this window itself from needing SessionTreeController/SessionProvisioningService/cost-monitor
/// references. <see cref="RepoRoot"/> doubles as the worktree-vs-plain discriminant, same as
/// AddSessionIntent.CreatesWorktree.
/// </summary>
internal sealed record BatchStartSessionPlan(
    string SessionName,
    string? Prompt,
    string? PlainWorkingDirectory,
    string? RepoRoot,
    string EffectiveFromBranch,
    string EffectiveToBranch,
    bool ToBranchExistsLocally)
{
    internal bool CreatesWorktree => this.RepoRoot is not null;
}
