# Design

## Context

`Tree` (`MainWindow.xaml`, `x:Name="Tree"`) is a plain WPF `TreeView` with no native hwnd of its
own. `OnItemPreviewMouseLeftButtonDown` unconditionally calls `Keyboard.Focus(this.Tree)` on every
click inside the tree (to defeat a separate, pre-existing focus-misrouting bug described in that
handler's own remarks), so after clicking a session row, `Tree` holds both WPF logical keyboard
focus and real Win32 focus (there is no longer a competing native hwnd holding it). `Tree`'s only
`KeyDown` handler, `OnTreeKeyDown`, recognizes F2 and Shift+Delete and marks them `Handled`;
everything else - crucially, ordinary character keys, which WPF surfaces as `TextInput`/
`PreviewTextInput`, not as a `KeyDown` carrying the typed character - falls through unhandled and
reaches no one.

A session's terminal (`WpfTerminalPane` → `TerminalContainer`, a true `HwndHost`-backed native
child `HWND` per `TerminalKeyRoutingHook`'s remarks) only receives keystrokes once it owns real
Win32 keyboard focus. `WpfTerminalPane.Focus()` calls `TerminalContainer.Focus()` (a WPF `Focus()`
call), which raises `GotFocus`, whose handler (`TerminalContainer_GotFocus`) calls the native
`SetFocus` on the terminal's own hwnd. That is the existing, already-used path for moving focus
*into* a terminal (see `ActivateTab`'s deferred `Pane.Focus()` call and
`OnTreePreviewMouseDown`'s).

Moving focus alone is not sufficient here: unlike a normal click-into-the-terminal flow (where the
keystroke arrives *after* the terminal already has focus), the keystroke that should trigger the
handoff has, by the time our handler runs, already been dispatched by WPF as a `TextInput`/
`KeyDown` against `Tree` - it was never sent as a native message to the terminal's hwnd, because at
dispatch time `Tree`, not the terminal, had focus. Changing focus going forward does not retroactively
deliver that first keystroke; it must be explicitly redelivered once focus has moved. This mirrors
the problem `TerminalKeyRoutingHook` already solves for the opposite direction (terminal has native
focus, but WPF's `TranslateAccelerator` still intercepts a few keys before the terminal sees them) -
`TerminalKeyRoutingHook`'s technique of resending a message straight to the terminal's hwnd via
`SendMessage` is the established precedent for "the terminal must see this exact keystroke" in this
codebase, but it addresses a fixed small key set, not forwarding ordinary typed text.

See proposal.md - Why / Impact for motivation and affected files.

## Goals / Non-Goals

**Goals:**
- Any ordinary character keystroke typed while a session row is selected and `Tree` has focus ends
  up in that session's terminal, including the first (triggering) character.
- Tree-owned keys (F2, Shift+Delete, navigation) behave exactly as today - no regression to rename,
  delete, or tree navigation.
- No change when there is no terminal to hand off to (project row selected, or no selection).

**Non-Goals:**
- IME composition / dead-key sequences and non-BMP input (surrogate pairs) - basic single
  `WM_CHAR`-per-keystroke forwarding is sufficient for v1; full IME passthrough is deferred.
- Changing `TerminalKeyRoutingHook`'s existing fixed-key routing (arrows, Ctrl+C/Z/Y) for a
  terminal that already has native focus - that path is unaffected and out of scope.
- Any change to focus behavior when the terminal is already focused (clicking the terminal pane
  directly already works today).

## Decisions

### Detect tree-owned vs. hand-off keys in two places, not one
`KeyDown` (`OnTreeKeyDown`) carries the virtual key for F2, Shift+Delete, and navigation keys
(Up/Down/Left/Right/Home/End/PageUp/PageDown), but never carries the actual typed character for an
ordinary letter/digit/symbol key - that only shows up on `TextInput`/`PreviewTextInput`. So:
- `OnTreeKeyDown` keeps owning F2/Shift+Delete, and additionally recognizes the navigation keys
  listed above as tree-owned (today they're implicitly tree-owned only because `TreeView`'s default
  handling consumes them; making that explicit here is what lets the "everything else hands off"
  rule be written as a single fallback instead of an open-ended exclusion list).
- A new `PreviewTextInput` handler on `Tree` is the hand-off trigger for ordinary character keys:
  if a session with a running terminal is selected, move focus to it and redeliver `e.Text`.
- Non-character, non-tree-owned `KeyDown` cases (e.g. Tab) are handled in `OnTreeKeyDown`'s existing
  fallback path the same way, since those *do* carry a usable virtual key.

Alternative considered: try to do everything from `OnTreeKeyDown` alone by reading
`KeyboardDevice.IsKeyDown`/translating virtual keys to characters by hand (keyboard layout, Shift
state, etc.). Rejected - WPF's `TextInput` pipeline already does this translation correctly
(layout, dead keys, Shift/CapsLock), and reimplementing it would be redundant and error-prone.

### Redeliver the triggering keystroke via a direct native message to the terminal hwnd
Once focus has moved (`Pane.Focus()`), synthesize the equivalent native message(s) - `WM_CHAR` for
the `PreviewTextInput` path, `WM_KEYDOWN`/`WM_KEYUP` for the `KeyDown` fallback path - and deliver
them straight to the terminal's own hwnd, the same `SendMessage`-to-hwnd technique
`TerminalKeyRoutingHook` already uses. This keeps the fix symmetric with the codebase's existing
Win32-interop pattern for "this exact keystroke must reach the terminal's native window," rather
than introducing a second, different mechanism.

Alternative considered: `SendInput`/`SendKeys`-style global input simulation. Rejected - it targets
whatever has OS-wide focus at the moment it executes, which is exactly the thing being changed
concurrently by `Pane.Focus()`; `SendMessage` directly to the known hwnd avoids any race with that
focus transfer.

Alternative considered: swallow the triggering keystroke and only forward *subsequent* ones (i.e.,
just move focus, accept that the first character typed is sometimes lost). Rejected - this is the
literal bug being fixed ("hello" minus "h" is still wrong), and the user's report specifically
calls out wanting the full string.

### Eligibility check mirrors the existing `LiveSession` pattern
Hand-off only applies when `Tree.SelectedItem is SessionNodeViewModel { LiveSession: { } session }`
- the same pattern `OnTreePreviewMouseDown` already uses to decide whether there's a terminal to
focus. A project node, or a session without a `LiveSession`, takes no action (current behavior:
keystroke dropped) rather than guessing at a different session to target.

## Risks / Trade-offs

- [Risk] Synthesizing `WM_CHAR`/`WM_KEYDOWN` by hand could diverge from exactly what a native
  keypress would have produced (e.g. for keys outside the BMP, or layouts with complex dead-key
  state) → Mitigation: non-goal above scopes v1 to the common case (plain `TextInput.Text`,
  typically one UTF-16 code unit per keystroke); revisit if real usage surfaces gaps.
- [Risk] Redelivering a key the tree *also* partially handled (double-handling) → Mitigation: the
  tree-owned key list is checked first and marks `e.Handled = true`, so hand-off only ever runs for
  keys the tree deliberately did not consume.
- [Risk] Focus transfer (`Pane.Focus()`) is asynchronous in the existing codebase pattern (deferred
  to `DispatcherPriority.ContextIdle` elsewhere) - redelivering the keystroke before the terminal
  actually has native focus would deliver it to the wrong hwnd → Mitigation: sequence the native
  resend to run after the same deferred focus transfer completes, not before it, following the
  existing deferral pattern rather than assuming synchronous focus.
