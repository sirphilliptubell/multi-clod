using System.Windows.Input;

namespace MultiClod.App;

/// <summary>
/// Classifies keyboard input on the Sessions panel tree: which keys the tree keeps for itself
/// versus which should hand off to the selected session's terminal - see MainWindow.OnTreeKeyDown
/// and OnTreePreviewTextInput, the only callers.
/// </summary>
internal static class SessionTreeKeyRouting
{
    /// <summary>
    /// F2 (rename), Shift+Delete (delete), and the tree's own navigation keys - these stay with
    /// the tree's existing handling and are never forwarded to a terminal.
    /// </summary>
    public static bool IsTreeOwnedKey(Key key, ModifierKeys modifiers)
    {
        if (key == Key.F2)
        {
            return true;
        }

        if (key == Key.Delete && modifiers == ModifierKeys.Shift)
        {
            return true;
        }

        return key is Key.Up or Key.Down or Key.Left or Key.Right or Key.Home or Key.End or Key.PageUp or Key.PageDown;
    }

    /// <summary>
    /// The running terminal to hand a non-tree-owned keystroke off to, or null when the current
    /// tree selection has none (no selection, a project row, or a session that hasn't been
    /// launched) - mirrors the eligibility check <c>OnTreePreviewMouseDown</c> already uses.
    /// </summary>
    public static TerminalSession? TryGetHandoffTarget(TreeNodeViewModel? selectedNode)
    {
        return selectedNode is SessionNodeViewModel { LiveSession: { } session } ? session : null;
    }
}
