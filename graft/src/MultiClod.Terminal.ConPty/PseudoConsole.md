# src/MultiClod.Terminal.ConPty/PseudoConsole.cs

- PseudoConsole · class · L10-L65 — internal sealed class PseudoConsole : IDisposable
- PseudoConsole · method · L16-L19 — private PseudoConsole(IntPtr handle)
- Handle · variable · L21-L21 — public IntPtr Handle { get; }
- Create · method · L23-L37 — internal static PseudoConsole Create(SafeFileHandle inputReadSide, SafeFileHandle outputWriteSide, int width, int height)
- Resize · method · L45-L53 — internal void Resize(int width, int height)
- Dispose · method · L55-L64 — public void Dispose()
