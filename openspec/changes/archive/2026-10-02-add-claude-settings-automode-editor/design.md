# Design

## Context

The app is a WPF rail/panel/canvas shell: `MainWindow.SetRailSection(RailSection)` toggles an accent
bar, a panel, and a canvas view per rail entry. The existing "Settings" entry has no panel and shows
`Settings\SettingsView` in the canvas; it persists app-owned preferences through `AppSettingsStore`
(typed record, whole-file rewrite). The Claude settings file is different: it is owned by Claude Code,
holds many unrelated keys the app knows nothing about, and can be edited concurrently by the user and by
Claude itself, so it must be edited by key path, never deserialized-and-rewritten as a typed record.

`Context\ClaudeConfigDirectory.Root` already resolves `CLAUDE_CONFIG_DIR` / `~/.claude` (used for the
user-level `CLAUDE.md`), so the settings file path reuses it. The App has no DI container and no
`System.IO.Abstractions`; tests use TUnit and real temp directories, and `MultiClod.App.Tests` can see
internals. The Greenshades `JsonEditor` (`Greenshades.Text.Json`) already implements the needed
operations (`SetValue`, `Remove`, `AddToArray`, `RemoveFromArray`, `GetValue`, plus a file wrapper) on
`System.Text.Json.Nodes`, but lives in an internal library tied to its DI and abstractions packages.
See proposal.md - Why for motivation and `specs/claude-settings-editor/spec.md` for behavior.

## Goals / Non-Goals

**Goals:**
- A reusable, dependency-free JSON key-path editor inside `MultiClod.App` so later Claude settings
  sections reuse it.
- A page that is a vertical stack of independent sections, so adding "Permissions" later is adding one
  section control, not reworking the page.
- All validation and edit decisions in plain, unit-testable classes; the WPF view is thin.

**Non-Goals:**
- Preserving comments, trailing commas, or original whitespace in `settings.json`.
- Watching the file for changes while the page is open (reload on show and on demand only).
- Editing managed, project, or local settings, or any key outside `autoMode`.
- Sharing the editor with the Greenshades library or referencing it.

## Decisions

**1. Port a trimmed copy of the Greenshades editor; do not reference the library.**
Copy `JsonPath`, the edit operations, and the file wrapper into `MultiClod.App\ClaudeSettings\Json\`,
dropping `ISingletonDependency`, `OneOf`, `IFileInfo` and the options-class hierarchy. Operations are
static/instance methods over `JsonObject` (`SetValue`, `Remove` with prune-empty-ancestors,
`AddToArray` with duplicate check, `RemoveFromArray`, `ReplaceInArray`, `GetValue`), and a small file
wrapper reads the file, applies a `Func<JsonObject, bool>` edit, and writes only if it reported a change.
*Alternative:* package/project reference to the library - rejected because it needs the private feed and
pulls in OneOf, Abstractions and DI for ~200 lines of logic, in a repo with no DI container. The
cost is a fork to keep in sync; the file header comment notes its origin.

**2. Edit by key path against a freshly read document; no cached document.**
Every user action does read → parse → mutate one path → serialize → write, so an external edit made
between actions is picked up rather than clobbered. The view-model re-reads after every write and shows
what is on disk. *Alternative:* hold a parsed `JsonObject` and write it back - rejected because it
silently overwrites concurrent changes (Claude Code itself writes `settings.json`).

**3. Strict parsing; refuse to write on anything unexpected.**
Parse with default `System.Text.Json` options (no comments, no trailing commas), because rewriting the
document would silently strip comments. Parse failure, non-object root, wrong-typed `autoMode`, or a
wrong-typed list yields a load error state: controls disabled, file untouched. Validation of "is this
shape editable" runs on load and again inside each edit delegate (the file may change in between), where
a violation throws a typed exception that is caught at the model boundary and surfaced as the page error.
*Alternative:* attempt to repair/overwrite bad shapes - rejected as destructive.

**4. Atomic write.**
Serialize to a temp file in the same directory, then `File.Replace` (or `File.Move` with overwrite when
the target does not exist). A crash or full disk therefore cannot leave a truncated `settings.json`.
Written as indented UTF-8 without BOM. Parsing tolerates a leading BOM.

**5. Order, formatting, and emptiness rules live in the editor, not the view.**
Re-serializing a `JsonObject` keeps property insertion order, so untouched keys keep their order and
`autoMode` is appended only when absent. `Remove`/`RemoveFromArray` prune an emptied list and then an
emptied `autoMode`. `classifyAllShell: false` is expressed as key removal so the file stays minimal.
These match the spec's "last removal cleans up" and "turn off" scenarios.

**6. In-place edit is a positional replace, not remove+add.**
Editing entry N replaces the array element at that index (verified against the entry text the row was
showing, so a concurrently reordered file is detected and reported as "changed on disk, reloaded" instead
of editing the wrong row). Remove+add would move the entry to the end and change evaluation-visible
ordering, and would conflict with the duplicate check.

**7. `"$defaults"` is modeled as a flag, not a row.**
The `AutoModeList` model splits the stored array into `IncludesDefaults` (is `"$defaults"` present) and
`Entries` (everything else, including non-string nodes as read-only rows). Toggling adds `"$defaults"` to
the array's end or removes it. Position of an existing `"$defaults"` is left alone when other entries are
edited. Non-string nodes are preserved untouched because edits address elements by index.

**8. Structure: model / view-model / view split under `ClaudeSettings\`.**
- `ClaudeSettingsFile` - path (from `ClaudeConfigDirectory.Root`), read, atomic write.
- `JsonKeyPathEditor` (+ `JsonPath`) - the ported edit operations.
- `AutoModeSettings` / `AutoModeList` - read-only snapshot parsed from the document plus validation.
- `AutoModeSettingsModel` - the operations the page invokes (add/edit/remove entry, set defaults,
  set classifyAllShell, reload), each returning the new snapshot or an error; the single seam tests call.
- `ClaudeSettingsView` (UserControl) - hosts a header with the file path and Reload, and a stack of
  section controls; `AutoModeSectionView` is the first. Explanatory text lives in XAML next to the
  control it explains.
`RailSection` gains `ClaudeSettings`; `MainWindow.SetRailSection` gets one more accent bar and canvas
branch beside Settings, and the page calls reload when shown.

**9. Rail icon is composed in XAML from existing assets.**
Reuse the sunburst ellipses (scaled down, top-left) and the `settings.png` OpacityMask gear (bottom-right)
inside the same 32×32 tile, overlapping slightly. No new image assets.

## Risks / Trade-offs

- [Re-serialization changes whitespace/line endings of a hand-formatted file, and drops comments] →
  Comments are refused up front (Decision 3) rather than silently lost; whitespace change is documented
  as a non-goal. The page's file path line includes a short note that the file is rewritten as indented
  JSON when saved.
- [Read-modify-write race with Claude Code writing the file at the same moment] → The window is the
  few milliseconds between read and replace; the atomic replace prevents corruption, and a lost update
  is bounded to that window. A retry-once on `IOException` (file briefly locked) covers transient locks.
- [Forked editor drifts from the Greenshades original] → Accepted; it is tiny and the origin is noted in
  its header comment.
- [Claude changes the `autoMode` schema (new keys, new `"$defaults"` semantics)] → Unknown keys under
  `autoMode` are untouched by design (Decision 2 and 5); the page only models keys documented at
  https://code.claude.com/docs/en/auto-mode-config.md.
- [User turns defaults off and weakens classifier protection] → Warning shown when a list has entries
  and defaults are off (spec: Built-in defaults toggle).
