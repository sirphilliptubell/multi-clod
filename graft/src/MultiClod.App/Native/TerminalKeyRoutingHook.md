# src/MultiClod.App/Native/TerminalKeyRoutingHook.cs

- TerminalKeyRoutingHook · class · L29-L142 — internal sealed class TerminalKeyRoutingHook : IDisposable
- TerminalKeyRoutingHook · method · L51-L71 — public TerminalKeyRoutingHook(Func<IntPtr> getMainWindowHwnd)
- Dispose · method · L73-L76 — public void Dispose()
- TryGetEmbeddedTerminalFocus · method · L78-L93 — private bool TryGetEmbeddedTerminalFocus(out IntPtr focused)
- IsRoutedKey · method · L95-L106 — private static bool IsRoutedKey(int vkey)
- IsArrowKey · method · L108-L111 — private static bool IsArrowKey(int vkey)
- NativeMethods · class · L113-L141 — private static class NativeMethods
- SetWindowsHookEx · method · L117-L118 — [DllImport("user32.dll", SetLastError = true)]
- UnhookWindowsHookEx · method · L120-L122 — [DllImport("user32.dll", SetLastError = true)]
- CallNextHookEx · method · L124-L125 — [DllImport("user32.dll")]
- GetFocus · method · L127-L128 — [DllImport("user32.dll")]
- GetAncestor · method · L130-L131 — [DllImport("user32.dll")]
- SendMessage · method · L133-L134 — [DllImport("user32.dll")]
- GetKeyState · method · L136-L137 — [DllImport("user32.dll")]
- GetCurrentThreadId · method · L139-L140 — [DllImport("kernel32.dll")]
