# src/MultiClod.Terminal.ConPty/Native/PseudoConsoleApi.cs

- PseudoConsoleApi · class · L11-L33 — internal static class PseudoConsoleApi
- COORD · struct · L15-L20 — [StructLayout(LayoutKind.Sequential)]
- CreatePseudoConsole · method · L22-L23 — [DllImport("kernel32.dll", SetLastError = true)]
- ResizePseudoConsole · method · L25-L26 — [DllImport("kernel32.dll", SetLastError = true)]
- ClosePseudoConsole · method · L28-L29 — [DllImport("kernel32.dll", SetLastError = true)]
- CreatePipe · method · L31-L32 — [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
