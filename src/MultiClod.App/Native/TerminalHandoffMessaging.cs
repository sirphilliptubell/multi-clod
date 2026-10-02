using System.Runtime.InteropServices;

namespace MultiClod.App.Native;

/// <summary>
/// Redelivers a keystroke that the Sessions panel tree decided not to keep for itself straight to
/// whichever embedded terminal hwnd currently owns real Win32 keyboard focus - the same
/// GetFocus()/SendMessage technique <see cref="TerminalKeyRoutingHook"/> uses to resend a captured
/// message, but driven from a single WPF event (<c>MainWindow.OnTreePreviewTextInput</c>/
/// <c>OnTreeKeyDown</c>, the only callers) instead of a thread-wide keyboard hook. Those callers
/// only invoke this after explicitly moving focus to the target terminal's pane, so by the time
/// this runs, <see cref="TryGetFocusedTerminalHwnd"/> should resolve to that same terminal.
/// </summary>
internal static class TerminalHandoffMessaging
{
    private const int WM_KEYDOWN = 0x0100;
    private const int WM_KEYUP = 0x0101;
    private const int WM_CHAR = 0x0102;
    private const uint GA_ROOT = 2;

    internal static bool TryGetFocusedTerminalHwnd(IntPtr mainWindowHwnd, out IntPtr terminalHwnd)
    {
        terminalHwnd = NativeMethods.GetFocus();

        if (terminalHwnd == IntPtr.Zero || mainWindowHwnd == IntPtr.Zero || terminalHwnd == mainWindowHwnd)
        {
            return false;
        }

        // A terminal's HwndHost is a true WS_CHILD of the main window (see
        // TerminalContainer.BuildWindowCore), so its root ancestor resolves back to the main
        // window's own hwnd - same check TerminalKeyRoutingHook uses to confirm the focused hwnd
        // really is an embedded terminal and not some other top-level window (RenameDialog, etc.).
        return NativeMethods.GetAncestor(terminalHwnd, GA_ROOT) == mainWindowHwnd;
    }

    internal static void SendChar(IntPtr terminalHwnd, char character)
    {
        NativeMethods.SendMessage(terminalHwnd, WM_CHAR, new IntPtr(character), IntPtr.Zero);
    }

    internal static void SendKey(IntPtr terminalHwnd, int vkey)
    {
        NativeMethods.SendMessage(terminalHwnd, WM_KEYDOWN, new IntPtr(vkey), IntPtr.Zero);
        NativeMethods.SendMessage(terminalHwnd, WM_KEYUP, new IntPtr(vkey), IntPtr.Zero);
    }

    private static class NativeMethods
    {
        [DllImport("user32.dll")]
        public static extern IntPtr GetFocus();

        [DllImport("user32.dll")]
        public static extern IntPtr GetAncestor(IntPtr hwnd, uint flags);

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
    }
}
