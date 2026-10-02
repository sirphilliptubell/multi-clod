using System.Windows.Input;
using MultiClod.Terminal.Abstractions;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class SessionTreeKeyRoutingTests
{
    [Test]
    [Arguments(Key.F2, ModifierKeys.None)]
    [Arguments(Key.F2, ModifierKeys.Shift)]
    [Arguments(Key.Delete, ModifierKeys.Shift)]
    [Arguments(Key.Up, ModifierKeys.None)]
    [Arguments(Key.Down, ModifierKeys.None)]
    [Arguments(Key.Left, ModifierKeys.None)]
    [Arguments(Key.Right, ModifierKeys.None)]
    [Arguments(Key.Home, ModifierKeys.None)]
    [Arguments(Key.End, ModifierKeys.None)]
    [Arguments(Key.PageUp, ModifierKeys.None)]
    [Arguments(Key.PageDown, ModifierKeys.None)]
    public async Task IsTreeOwnedKey_OwnedCombination_ReturnsTrue(Key key, ModifierKeys modifiers)
    {
        await Assert.That(SessionTreeKeyRouting.IsTreeOwnedKey(key, modifiers)).IsTrue();
    }

    [Test]
    [Arguments(Key.A, ModifierKeys.None)]
    [Arguments(Key.D1, ModifierKeys.None)]
    [Arguments(Key.Space, ModifierKeys.None)]
    [Arguments(Key.Enter, ModifierKeys.None)]
    [Arguments(Key.Tab, ModifierKeys.None)]
    [Arguments(Key.Delete, ModifierKeys.None)]
    [Arguments(Key.A, ModifierKeys.Control)]
    public async Task IsTreeOwnedKey_NonOwnedCombination_ReturnsFalse(Key key, ModifierKeys modifiers)
    {
        await Assert.That(SessionTreeKeyRouting.IsTreeOwnedKey(key, modifiers)).IsFalse();
    }

    [Test]
    public async Task TryGetHandoffTarget_SessionWithLiveSession_ReturnsIt()
    {
        var node = new SessionNodeViewModel(Guid.NewGuid(), Guid.NewGuid(), "test", Path.GetTempPath(), hasBeenStarted: true);
        var session = new TerminalSession(Path.GetTempPath(), new FakeSessionHost());
        node.AttachLiveSession(session);

        await Assert.That(SessionTreeKeyRouting.TryGetHandoffTarget(node)).IsEqualTo(session);
    }

    [Test]
    public async Task TryGetHandoffTarget_SessionWithoutLiveSession_ReturnsNull()
    {
        var node = new SessionNodeViewModel(Guid.NewGuid(), Guid.NewGuid(), "test", Path.GetTempPath(), hasBeenStarted: true);

        await Assert.That(SessionTreeKeyRouting.TryGetHandoffTarget(node)).IsNull();
    }

    [Test]
    public async Task TryGetHandoffTarget_ProjectNode_ReturnsNull()
    {
        var node = new ProjectNodeViewModel(Guid.NewGuid(), "project");

        await Assert.That(SessionTreeKeyRouting.TryGetHandoffTarget(node)).IsNull();
    }

    [Test]
    public async Task TryGetHandoffTarget_NoSelection_ReturnsNull()
    {
        await Assert.That(SessionTreeKeyRouting.TryGetHandoffTarget(null)).IsNull();
    }

    // Minimal ISessionHost stub - same shape as SessionNodeViewModelTests' own, kept file-local
    // per that file's own remarks on why it isn't shared.
    private sealed class FakeSessionHost : ISessionHost
    {
        public ITerminalPane Pane => throw new NotSupportedException();

        public SessionState State => SessionState.NotStarted;

        public int? LastExitCode => null;

        public string LastOutputTail => string.Empty;

#pragma warning disable CS0067 // never raised - TerminalSession only needs to subscribe successfully
        public event EventHandler<SessionState>? StateChanged;

        public event EventHandler<string>? TitleChanged;

        public event EventHandler? InterruptDetected;

        public event EventHandler? ApiErrorDetected;
#pragma warning restore CS0067

        public void Start(TerminalLaunchOptions options)
        {
        }

        public void Stop()
        {
        }

        public void Dispose()
        {
        }
    }
}
