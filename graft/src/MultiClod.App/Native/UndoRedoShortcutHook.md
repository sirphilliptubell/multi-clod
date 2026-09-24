# src/MultiClod.App/Native/UndoRedoShortcutHook.cs

- UndoRedoShortcutHook · class · L16-L83 — internal sealed class UndoRedoShortcutHook : IDisposable
- UndoRedoShortcutHook · method · L27-L56 — public UndoRedoShortcutHook(Func<bool> isModalDialogOpen, Action onUndo, Action onRedo)
- Dispose · method · L58-L61 — public void Dispose()
- NativeMethods · class · L63-L82 — private static class NativeMethods
- SetWindowsHookEx · method · L67-L68 — [DllImport("user32.dll", SetLastError = true)]
- UnhookWindowsHookEx · method · L70-L72 — [DllImport("user32.dll", SetLastError = true)]
- CallNextHookEx · method · L74-L75 — [DllImport("user32.dll")]
- GetKeyState · method · L77-L78 — [DllImport("user32.dll")]
- GetCurrentThreadId · method · L80-L81 — [DllImport("kernel32.dll")]
