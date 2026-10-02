# tests/MultiClod.App.Tests/SessionTreeKeyRoutingTests.cs

- SessionTreeKeyRoutingTests · class · L9-L107 — public sealed class SessionTreeKeyRoutingTests
- IsTreeOwnedKey_OwnedCombination_ReturnsTrue · method · L11-L26 — [Test]
- IsTreeOwnedKey_NonOwnedCombination_ReturnsFalse · method · L28-L39 — [Test]
- TryGetHandoffTarget_SessionWithLiveSession_ReturnsIt · method · L41-L49 — [Test]
- TryGetHandoffTarget_SessionWithoutLiveSession_ReturnsNull · method · L51-L57 — [Test]
- TryGetHandoffTarget_ProjectNode_ReturnsNull · method · L59-L65 — [Test]
- TryGetHandoffTarget_NoSelection_ReturnsNull · method · L67-L71 — [Test]
- FakeSessionHost · class · L75-L106 — private sealed class FakeSessionHost : ISessionHost
- Pane · variable · L77-L77 — public ITerminalPane Pane => throw new NotSupportedException();
- State · variable · L79-L79 — public SessionState State => SessionState.NotStarted;
- LastExitCode · variable · L81-L81 — public int? LastExitCode => null;
- LastOutputTail · variable · L83-L83 — public string LastOutputTail => string.Empty;
- Start · method · L95-L97 — public void Start(TerminalLaunchOptions options)
- Stop · method · L99-L101 — public void Stop()
- Dispose · method · L103-L105 — public void Dispose()
