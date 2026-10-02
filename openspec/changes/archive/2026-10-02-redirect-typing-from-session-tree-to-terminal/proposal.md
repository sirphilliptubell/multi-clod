# Proposal

## Why

Clicking a session row in the Sessions panel's tree gives WPF keyboard focus to the tree control
itself (`MainWindow.xaml.cs`'s `OnItemPreviewMouseLeftButtonDown` unconditionally calls
`Keyboard.Focus(this.Tree)` on every click, to work around focus misrouting while a terminal holds
native Win32 focus - see that handler's remarks). The tree's `KeyDown` handler (`OnTreeKeyDown`)
only recognizes F2 (rename) and Shift+Delete; every other keystroke, including ordinary typing, is
left unhandled and never reaches the selected session's terminal. The user has to click into the
terminal pane itself before typing works, which is not obvious and breaks the expected "click a
session, start typing" flow.

## What Changes

- The session tree's key handling distinguishes keys it owns (F2 for rename, arrow keys and other
  tree navigation, Shift+Delete) from keys it does not.
- Any other keystroke - most importantly ordinary printable text entry - while a session row is
  selected shifts WPF/native focus to that session's terminal pane and delivers the triggering
  keystroke to it, instead of being silently dropped.
- Keys with no session selected, or where the selection is a project node (no terminal to hand off
  to), keep today's behavior (dropped, or whatever the tree already does with them).

## Capabilities

### New Capabilities
- `session-tree-keyboard-handoff`: defines which keys the Sessions panel tree keeps for itself
  versus hands off to the selected session's terminal, and the handoff behavior itself (focus
  change + keystroke delivery, including the first keystroke of the sequence).

### Modified Capabilities
(none - no existing spec covers the Sessions panel tree's keyboard handling)

## Impact

- `src/MultiClod.App/MainWindow.xaml.cs`: `OnTreeKeyDown` (currently only handles F2 / Shift+Delete)
  gains the fallback handoff path; likely also needs a `PreviewTextInput` (or similar) handler on
  `Tree`, since ordinary character keys surface as `TextInput`, not as a `KeyDown` your code can
  read the character from.
- Possibly `src/MultiClod.App/Native/TerminalKeyRoutingHook.cs` and friends (`ShiftDeleteHook`,
  `UndoRedoShortcutHook`) for precedent on resending a Win32 key/char message to the terminal's
  hwnd once focus has moved - the existing hook only redelivers a fixed set of keys (arrows,
  Ctrl+C/Z/Y) to a terminal that *already* has native focus, which is the opposite direction from
  what's needed here.
- No change to `WpfTerminalControl`/`TerminalContainer` is anticipated, but its focus-taking and
  message-handling entry points (`TerminalContainer_GotFocus`, its message hook) are the surface
  design.md needs to confirm against.
