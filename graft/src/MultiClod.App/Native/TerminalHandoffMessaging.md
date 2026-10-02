# src/MultiClod.App/Native/TerminalHandoffMessaging.cs

- TerminalHandoffMessaging · class · L14-L59 — internal static class TerminalHandoffMessaging
- TryGetFocusedTerminalHwnd · method · L21-L35 — internal static bool TryGetFocusedTerminalHwnd(IntPtr mainWindowHwnd, out IntPtr terminalHwnd)
- SendChar · method · L37-L40 — internal static void SendChar(IntPtr terminalHwnd, char character)
- SendKey · method · L42-L46 — internal static void SendKey(IntPtr terminalHwnd, int vkey)
- NativeMethods · class · L48-L58 — private static class NativeMethods
- GetFocus · method · L50-L51 — [DllImport("user32.dll")]
- GetAncestor · method · L53-L54 — [DllImport("user32.dll")]
- SendMessage · method · L56-L57 — [DllImport("user32.dll")]
