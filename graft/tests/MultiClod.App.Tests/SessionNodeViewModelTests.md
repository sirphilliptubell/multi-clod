# tests/MultiClod.App.Tests/SessionNodeViewModelTests.cs

- SessionNodeViewModelTests · class · L9-L141 — public sealed class SessionNodeViewModelTests
- Activity_DormantNode_FallsBackToPersistedLastActivity · method · L11-L22 — [Test]
- AttachLiveSession_SettledActivity_MirrorsIntoLastActivity · method · L24-L42 — [Test]
- DetachLiveSession_FallsBackToLastMirroredActivity · method · L44-L58 — [Test]
- ProvisioningState_InProgress_SetsIsProvisioning · method · L60-L69 — [Test]
- ProvisioningState_SubmoduleCheckoutFailed_SetsHasProvisioningWarningNotInvalid · method · L71-L84 — [Test]
- RecordProvisioningOutcome_Succeeded_SetsDoneActivity · method · L86-L95 — [Test]
- RecordProvisioningOutcome_Failed_SetsErrorActivity · method · L97-L105 — [Test]
- FakeSessionHost · class · L109-L140 — private sealed class FakeSessionHost : ISessionHost
- Pane · variable · L111-L111 — public ITerminalPane Pane => throw new NotSupportedException();
- State · variable · L113-L113 — public SessionState State => SessionState.NotStarted;
- LastExitCode · variable · L115-L115 — public int? LastExitCode => null;
- LastOutputTail · variable · L117-L117 — public string LastOutputTail => string.Empty;
- Start · method · L129-L131 — public void Start(TerminalLaunchOptions options)
- Stop · method · L133-L135 — public void Stop()
- Dispose · method · L137-L139 — public void Dispose()
