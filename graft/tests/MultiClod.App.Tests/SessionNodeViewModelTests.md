# tests/MultiClod.App.Tests/SessionNodeViewModelTests.cs

- SessionNodeViewModelTests · class · L10-L175 — public sealed class SessionNodeViewModelTests
- Activity_DormantNode_FallsBackToPersistedLastActivity · method · L12-L23 — [Test]
- AttachLiveSession_SettledActivity_MirrorsIntoLastActivity · method · L25-L43 — [Test]
- DetachLiveSession_FallsBackToLastMirroredActivity · method · L45-L59 — [Test]
- ProvisioningState_InProgress_SetsIsProvisioning · method · L61-L70 — [Test]
- ProvisioningState_SubmoduleCheckoutFailed_SetsHasProvisioningWarningNotInvalid · method · L72-L85 — [Test]
- RecordProvisioningOutcome_Succeeded_SetsDoneActivity · method · L87-L96 — [Test]
- RecordProvisioningOutcome_Failed_SetsErrorActivity · method · L98-L106 — [Test]
- UpdateIsWorktree_DefaultsFalse_ThenReflectsLatestDetection · method · L108-L123 — [Test]
- UpdateLastModelTier_DefaultsNull_ThenReflectsLatestDetection · method · L125-L139 — [Test]
- FakeSessionHost · class · L143-L174 — private sealed class FakeSessionHost : ISessionHost
- Pane · variable · L145-L145 — public ITerminalPane Pane => throw new NotSupportedException();
- State · variable · L147-L147 — public SessionState State => SessionState.NotStarted;
- LastExitCode · variable · L149-L149 — public int? LastExitCode => null;
- LastOutputTail · variable · L151-L151 — public string LastOutputTail => string.Empty;
- Start · method · L163-L165 — public void Start(TerminalLaunchOptions options)
- Stop · method · L167-L169 — public void Stop()
- Dispose · method · L171-L173 — public void Dispose()
