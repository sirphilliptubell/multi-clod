# Proposal

## Why

Claude Code's `autoMode` block in the user-level `settings.json` (`environment`, `allow`, `soft_deny`,
`hard_deny`, `classifyAllShell`) controls what Claude's auto-mode classifier trusts and blocks, but it is
only editable by hand-writing prose rules into JSON, with no explanation of how the lists interact. The
app's existing Settings page only covers multi-clod's own preferences. People who run sessions in auto
mode need a safe, explained place to manage these rules without risking the rest of their
`settings.json` (hooks, permissions, plugins, ...).

## What Changes

- Add a new rail entry, "Claude Settings", directly below the existing Settings icon. Its icon combines
  the Claude sunburst (top-left) with the settings gear (bottom-right), slightly overlapping.
- Add a canvas page for the new entry that edits the user-level Claude `settings.json` (resolved from
  `CLAUDE_CONFIG_DIR`, falling back to `~/.claude`). The page is a stack of sections so more sections
  (e.g. permissions) can be added later without rework; this change ships only the **Auto mode
  classifier** section.
- The Auto mode section edits `autoMode.environment`, `autoMode.allow`, `autoMode.soft_deny` and
  `autoMode.hard_deny` as lists of prose entries (add, edit, remove), each with an "Include built-in
  defaults" toggle that adds or removes the `"$defaults"` entry, and edits `autoMode.classifyAllShell`
  as a boolean. Each control carries an explanation, and the section explains the classifier's
  precedence (`hard_deny` > `soft_deny` > `allow` > explicit user intent).
- Edits are targeted and non-destructive: only the specific key being changed is touched, and every
  other setting in the file is preserved. If the file cannot be parsed, nothing is written and the
  page shows an error.
- Add a small JSON-editing component inside `MultiClod.App`, ported (trimmed) from the Greenshades
  `JsonEditor`, that performs set/remove/add-to-array/remove-from-array/get by key path.
- Update `CLAUDE.md` to describe the new rail entry.

## Capabilities

### New Capabilities
- `claude-settings-editor`: the Claude Settings rail entry and page, including the Auto mode
  classifier section and the safe, targeted editing of the user-level Claude `settings.json`.

### Modified Capabilities
<!-- None: no existing spec's requirements change. -->

## Impact

- `src/MultiClod.App`: `MainWindow.xaml`/`.xaml.cs` (new rail icon, `RailSection`, canvas
  visibility), `RailSection.cs`, a new `ClaudeSettings` folder (view, view-model/model, JSON editor,
  `settings.json` path resolution), reuse of `Context\ClaudeConfigDirectory`.
- `tests/MultiClod.App.Tests`: new unit tests for the JSON editor and the autoMode model.
- `CLAUDE.md`: rail description.
- No new package dependencies; the Greenshades library is deliberately not referenced.
- Non-goals: managed settings, project/local settings files (Claude ignores `autoMode` there),
  editing `permissions` or other sections, and preserving JSON comments (the file is rewritten as
  standard indented JSON).
