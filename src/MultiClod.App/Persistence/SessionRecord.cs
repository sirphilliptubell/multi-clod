using MultiClod.App.Provisioning;

namespace MultiClod.App.Persistence;

/// <summary>
/// A persisted session's identity and launch metadata. Referenced by <see cref="SessionHierarchyNode"/>
/// via <see cref="Id"/> so the tree's shape and a session's data can change independently.
/// </summary>
public sealed class SessionRecord
{
    public required Guid Id { get; init; }

    public required Guid ClaudeSessionId { get; init; }

    public required string Name { get; set; }

    public required string WorkingDirectory { get; set; }

    public bool HasBeenStarted { get; set; }

    // Last-known terminal title Claude Code set via an OSC 0/2 escape sequence, if any - shown in
    // the pane's title bar in place of Name once detected, and kept here so it still shows for a
    // stopped session before it's relaunched. Additive/nullable so old sessions.json files without
    // this field still deserialize fine.
    public string? DetectedTitle { get; set; }

    // Last known "settled" SessionActivity (NeedsInput/Done/Interrupted, or Idle once
    // acknowledged) - see SessionNodeViewModel.OnLiveSessionPropertyChanged, the only writer.
    // Working is deliberately never persisted here: it only means something while a turn is
    // genuinely in flight, and nothing survives a restart to ever clear it back off again.
    // Non-nullable and defaulting to Idle (enum value 0) is intentional - an old sessions.json
    // written before this field existed just deserializes it as Idle, which is exactly the
    // fallback a never-recorded session should show.
    public SessionActivity LastActivity { get; set; }

    // Additive/nullable-default like DetectedTitle/LastActivity above - see
    // SessionProvisioningState's remarks for what each value means. A session still marked
    // InProgress on load (the app closed mid-checkout) is normalized by SessionTreeController.Load,
    // not here, since that decision needs to check whether WorkingDirectory actually exists.
    public SessionProvisioningState ProvisioningState { get; set; }

    // Path to the retained git-output log for the checkout this session is/was Provisioning
    // through - see SessionProvisioningService. Null once provisioning has never run or succeeded
    // (nothing to show); set for InProgress and SubmoduleCheckoutFailed, and also left set when a
    // `worktree add` failure resets ProvisioningState back to None, so the log stays reachable.
    public string? ProvisioningLogPath { get; set; }

    // The "Checkout Submodules Recursively" choice made when this session was created - retained
    // (rather than falling back to AppSettings.CheckoutSubmodulesRecursivelyByDefault, which may
    // have changed since) so "Retry Submodule Checkout" reruns with the same flag the original
    // attempt used. Meaningless/unused once ProvisioningLogPath is null.
    public bool ProvisioningCheckoutRecursive { get; set; }
}
