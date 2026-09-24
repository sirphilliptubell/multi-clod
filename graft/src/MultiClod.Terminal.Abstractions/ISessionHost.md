# src/MultiClod.Terminal.Abstractions/ISessionHost.cs

- ISessionHost · interface · L7-L39 — public interface ISessionHost : IDisposable
- Pane · variable · L9-L9 — ITerminalPane Pane { get; }
- State · variable · L11-L11 — SessionState State { get; }
- LastExitCode · variable · L18-L18 — int? LastExitCode { get; }
- LastOutputTail · variable · L24-L24 — string LastOutputTail { get; }
- Start · method · L36-L36 — void Start(TerminalLaunchOptions options);
- Stop · method · L38-L38 — void Stop();
