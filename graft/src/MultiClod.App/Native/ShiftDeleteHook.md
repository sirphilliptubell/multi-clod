# src/MultiClod.App/Native/ShiftDeleteHook.cs

- ShiftDeleteHook · class · L14-L69 — internal sealed class ShiftDeleteHook : IDisposable
- ShiftDeleteHook · method · L24-L42 — public ShiftDeleteHook(Action onPressed)
- Dispose · method · L44-L47 — public void Dispose()
- NativeMethods · class · L49-L68 — private static class NativeMethods
- SetWindowsHookEx · method · L53-L54 — [DllImport("user32.dll", SetLastError = true)]
- UnhookWindowsHookEx · method · L56-L58 — [DllImport("user32.dll", SetLastError = true)]
- CallNextHookEx · method · L60-L61 — [DllImport("user32.dll")]
- GetKeyState · method · L63-L64 — [DllImport("user32.dll")]
- GetCurrentThreadId · method · L66-L67 — [DllImport("kernel32.dll")]
