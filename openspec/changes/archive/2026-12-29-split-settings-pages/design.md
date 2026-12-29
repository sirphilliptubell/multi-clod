# Design

## Context

See proposal.md for motivation. Relevant current state:

- `MainWindow.SetRailSection` switches sections by toggling `Visibility`. The Settings section shows `SettingsView` in the canvas and leaves the middle panel empty.
- `SettingsView` raises one event per setting, and `MainWindow` persists each through `AppSettingsStore` to Multi-Clod's own data directory. Everything on it is app-only. The permission mode is passed as `--permission-mode` on a new session's command line, and `ClaudeDefault` passes no flag.
- `ClaudeEnvironmentResolver` already reads Claude's user-level `settings.json` through `ClaudeConfigDirectory.Root`. Nothing in the app writes to it.
- `JsonFileStore<T>` round-trips a typed object, treats corrupt files as empty, and swallows save errors. All three would lose data or hide failures on a file the app doesn't own.

Claude Code constraints, from its documentation:

- `cleanupPeriodDays` defaults to 30 and has a minimum of 1; 0 is a validation error. Cleanup runs in the background after a session starts and pauses when the retention period can't be determined.
- `permissions.defaultMode` accepts `default` (Manual; `manual` is an alias), `acceptEdits`, `plan`, `auto`, `dontAsk` and `bypassPermissions`. Managed, project and local settings outrank the user file, and `--permission-mode` outranks them all.
- Settings files are strict JSON, without comments or trailing commas.

## Goals / Non-Goals

**Goals:**
- Never lose or alter content in Claude's settings file beyond the edited key.
- Keep file and decision logic free of WPF so it can be unit tested.
- Make adding another Claude setting later cheap.

**Non-Goals:**
- A generic, schema-driven settings editor.
- Preserving the file's exact whitespace.
- Computing the mode that finally applies after project and managed settings.

## Decisions

### 1. A dedicated store that edits a JSON DOM

Add `ClaudeSettings/ClaudeUserSettingsStore.cs`, with a path override for tests. `Load()` returns a snapshot that is either usable (with both values) or unusable (with a reason). A save re-reads the file, sets or removes one key in a `JsonObject`, and writes the result.

- `JsonObject` keeps unknown keys and their order. A typed model would drop unknown keys, so `JsonFileStore<T>` is not reused.
- Serialize indented with `JavaScriptEncoder.UnsafeRelaxedJsonEscaping`, so non-ASCII text and characters such as `&` in hook commands aren't rewritten as `\u` escapes.
- Treat an empty file, a non-object root, `permissions` that isn't an object, duplicate keys, and I/O errors as unusable. `JsonObject` reports duplicate keys lazily through `ArgumentException`, so force that check during the read.
- A missing file is usable and empty. Removing a key from a missing file writes nothing.
- When removing `defaultMode` leaves `permissions` empty, remove `permissions` too.

*Alternative:* replace text at the key's position to keep formatting exact. Rejected as fragile for little benefit, since Claude rewrites this file itself.

### 2. Atomic writes that respect links

Write a uniquely named temporary file next to the target, then move it over the target. If `settings.json` is a symbolic link, as in dotfiles setups, resolve the final target first so that the link survives. Save returns success or an error message and never swallows a failure. The temporary file is removed on failure.

### 3. Retention logic is separate from the view

A small WPF-free type maps between the raw value and the dropdown choice, validates custom input, and decides whether a change shortens retention. An absent value counts as 30. An invalid value counts as unlimited: Claude pauses cleanup in that state, so fixing the value can start deletion.

The comparison uses a value read immediately before the confirmation, not the one loaded with the page. The 36500 upper limit is ours, chosen to stay far from date arithmetic limits; Claude documents no maximum.

### 4. A dropdown plus "Custom..." rather than an editable combo box

An editable combo box blurs "30 days" with "Default (30 days)", needs text parsing for its own labels, and has no clear commit point, which matters when a commit can lead to deletion. "Custom..." reveals a number field that commits on Enter or on losing focus.

### 5. Separate view, with the store owned by MainWindow

Add `Settings/ClaudeSettingsView.xaml`. `SettingsView` keeps its class name and events, and only its heading, scope text and permission mode option change. Both views use the same styles.

`ClaudeSettingsView` gets the store and calls it directly, unlike `SettingsView`'s events: each save can fail or be declined, so the view needs the result to revert its controls. Programmatic changes use the existing `suppressChangeEvents` pattern, so refreshing never writes.

### 6. Page list in the middle panel

Add a `SettingsPanel` `ListBox` with two items, spanning the same rows as `ContextPanel`, and a `currentSettingsPage` field that lasts for the process only. A `ListBox` provides selection and keyboard use without custom work. `SetRailSection` shows the panel and delegates to a method that shows the selected page.

### 7. Refresh on show and on window activation

Reload the Claude page when it is shown and on `Window.Activated` while it is visible. Skip the reload while the custom field has uncommitted input, or while the confirmation is open, since closing a dialog also activates the window. A `FileChangeWatcher` was considered and rejected: saves re-read the file anyway, so a live watcher adds little.

The Multi-Clod page re-reads the global mode at the same moments to label its first option.

### 8. Vector icons composed from existing artwork

Build both icons in XAML as a shared resource dictionary: the gear from `Assets/settings.png` as an opacity mask in the theme's foreground color, with bursts in `AccentCoral` overlaid at the lower right. The burst reuses the rail's six-petal design. Three bursts are hard to read at 24px, so the page list uses icons of about 32px, with a background-colored cutout separating the bursts from the gear. New PNG files were rejected because they would not follow the theme.

### 9. Global permission mode values

Write `default` for Manual, the canonical value, and read both `default` and `manual` as Manual. Keep these values separate from `ClaudePermissionMode`: that enum models command-line flags, uses `manual`, and is persisted in Multi-Clod's settings. The global list includes "Don't ask" so an existing value can be shown properly. The app's override list is unchanged.

## Risks / Trade-offs

- [Another program writes between our read and our move, and its change is lost] → Keep the read, edit and move together with no user interaction in between. The remaining window is milliseconds, and Claude's file has no locking protocol to join.
- [Indentation or line endings change on first save] → Accepted. Values and order are preserved.
- [Shortening retention deletes transcripts permanently] → Confirmation that also covers "Default" and repairing an invalid value.
- [Project or managed settings override what the page shows] → The page says so; it does not try to compute the result.
- [Debug builds have a separate data root but would edit the real Claude settings] → Test with `CLAUDE_CONFIG_DIR` pointing at a scratch directory, and document this in `CLAUDE.md`. Automated tests always pass an explicit path.
- [Claude changes its default or adds modes] → "Default" is stored as an absent key, so behavior stays correct and only the "30 days" label would be outdated. Unknown modes are shown and preserved.

## Migration Plan

No data migration. Multi-Clod's settings file and enum names are unchanged, so rolling back to an earlier version is safe, and any Claude settings already saved remain valid.
