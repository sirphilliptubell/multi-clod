# Tasks

## 1. Tree-owned key classification

- [x] 1.1 Extract a pure predicate (e.g. `IsTreeOwnedKey(Key key, ModifierKeys modifiers)`) covering
      F2, Shift+Delete, and the navigation keys (Up, Down, Left, Right, Home, End, PageUp, PageDown)
      - verify with unit tests in `tests/MultiClod.App.Tests` asserting true for each owned
      combination and false for a representative sample of letters/digits/symbols and for Tab.
- [x] 1.2 Wire `OnTreeKeyDown` to use the predicate from 1.1 instead of its current inline
      `e.Key == Key.F2` / `Shift+Delete` checks, keeping existing behavior for those two cases -
      verify by running the new unit tests from 1.1 plus a manual check that F2 still opens rename
      and Shift+Delete still deletes.

## 2. Keystroke hand-off to the selected session's terminal

- [x] 2.1 Add the eligibility check (`Tree.SelectedItem is SessionNodeViewModel { LiveSession: {} session }`,
      mirroring `OnTreePreviewMouseDown`) as a shared helper usable from both the `PreviewTextInput`
      and `KeyDown` hand-off paths - verify with a unit test that it returns the session only for a
      selected `SessionNodeViewModel` with a non-null `LiveSession`, and `null`/false for a project
      node or no selection.
- [x] 2.2 Add a `PreviewTextInput` handler on `Tree` (wired in `MainWindow.xaml`) that, when 2.1 finds
      an eligible session, moves focus to its terminal (`Pane.Focus()`, deferred the same way the
      existing `OnTreePreviewMouseDown`/`ActivateTab` code defers it) and resends `e.Text` as a
      native `WM_CHAR` to the terminal's hwnd once focus has landed, then marks `e.Handled = true`
      - verify manually: select a session with a running terminal, type "hello" without clicking the
      terminal first, and confirm "hello" (including the leading "h") appears in the terminal.
- [x] 2.3 Extend `OnTreeKeyDown`'s fallback (keys that are not tree-owned per 1.1 and are not
      handled by `PreviewTextInput`, e.g. Tab) to perform the same focus-then-resend hand-off using
      `WM_KEYDOWN`/`WM_KEYUP` instead of `WM_CHAR` - verify manually: select a session, press Tab,
      and confirm the terminal receives it (e.g. shell completion fires) instead of the tree
      consuming or dropping it.
- [x] 2.4 Confirm the no-eligible-terminal paths are inert: selecting a project row or nothing and
      typing takes the same code path as 2.1's negative case and performs no focus change or resend
      - verify manually that typing with a project row selected does nothing observable and raises
      no exception (check the debug log for unhandled exceptions).

## 3. Regression check

- [x] 3.1 Manually re-verify the existing tree interactions this change touches are unaffected:
      F2 rename, Shift+Delete delete, Up/Down/Left/Right/Home/End/PageUp/PageDown navigation, and
      clicking directly into a terminal (today's working path) - run the app via the `run` skill's
      pattern for this project and exercise each from the Sessions panel.
