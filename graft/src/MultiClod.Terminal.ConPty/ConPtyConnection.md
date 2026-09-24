# src/MultiClod.Terminal.ConPty/ConPtyConnection.cs

- ConPtyConnection · class · L13-L385 — public sealed class ConPtyConnection : IPtyConnection
- ConPtyConnection · method · L71-L74 — public ConPtyConnection(TerminalLaunchOptions options)
- Start · method · L86-L113 — public void Start()
- WriteInput · method · L115-L128 — public void WriteInput(string data)
- Resize · method · L130-L142 — public void Resize(uint rows, uint columns)
- Dispose · method · L144-L208 — public void Dispose()
- PumpOutput · method · L210-L251 — private void PumpOutput(CancellationToken cancellationToken)
- ScanForTitleSequences · method · L256-L311 — private void ScanForTitleSequences(string text)
- SetPendingTitleSequence · method · L313-L316 — private void SetPendingTitleSequence(string value)
- ScanForInterruptMarker · method · L323-L333 — private void ScanForInterruptMarker(string text)
- ScanForApiErrorMarker · method · L339-L349 — private void ScanForApiErrorMarker(string text)
- AppendToOutputTail · method · L351-L363 — private void AppendToOutputTail(string text)
- OnProcessExited · method · L365-L384 — private void OnProcessExited(object? sender, EventArgs e)
