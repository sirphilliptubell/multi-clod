# src/MultiClod.Terminal.Wpf/WpfSessionHost.cs

- WpfSessionHost · class · L11-L114 — public sealed class WpfSessionHost : ISessionHost
- WpfSessionHost · method · L16-L19 — public WpfSessionHost()
- Pane · variable · L29-L29 — public ITerminalPane Pane { get; }
- State · variable · L31-L31 — public SessionState State { get; private set; } = SessionState.NotStarted;
- LastExitCode · variable · L33-L33 — public int? LastExitCode { get; private set; }
- LastOutputTail · variable · L35-L35 — public string LastOutputTail { get; private set; } = string.Empty;
- Start · method · L37-L60 — public void Start(TerminalLaunchOptions options)
- Stop · method · L62-L74 — public void Stop()
- Dispose · method · L76-L85 — public void Dispose()
- OnConnectionExited · method · L87-L92 — private void OnConnectionExited(object? sender, ProcessExitedEventArgs e)
- OnConnectionTitleChanged · method · L94-L97 — private void OnConnectionTitleChanged(object? sender, string title)
- OnConnectionInterruptDetected · method · L99-L102 — private void OnConnectionInterruptDetected(object? sender, EventArgs e)
- OnConnectionApiErrorDetected · method · L104-L107 — private void OnConnectionApiErrorDetected(object? sender, EventArgs e)
- SetState · method · L109-L113 — private void SetState(SessionState state)
