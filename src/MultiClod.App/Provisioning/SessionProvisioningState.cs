namespace MultiClod.App.Provisioning;

/// <summary>
/// Lifecycle of a session created via AddSessionDialog's "Create a git worktree" + "Checkout
/// Submodules" options, whose `git worktree add`/`git submodule update` now run in the background
/// instead of blocking the dialog - see SessionProvisioningService.
///
/// Deliberately has no "worktree add failed" member: that failure means the session's
/// WorkingDirectory never came to exist, which SessionValidator already reports as
/// WorkingDirectoryMissing on its own. A session in that state has ProvisioningState reset to
/// None once the job ends, with its (retained) log path as the only trace of what happened -
/// see SessionProvisioningService.
/// </summary>
public enum SessionProvisioningState
{
    None,
    InProgress,
    SubmoduleCheckoutFailed,
}
