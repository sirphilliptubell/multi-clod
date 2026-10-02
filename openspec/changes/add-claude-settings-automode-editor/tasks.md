# Tasks

## 1. JSON key-path editor

- [x] 1.1 Add `src/MultiClod.App/ClaudeSettings/Json/JsonPath.cs` and `JsonKeyPathEditor.cs` (SetValue, Remove with prune-empty-ancestors, AddToArray with duplicate check, RemoveFromArray, ReplaceInArray by index with expected-value check, GetValue; strict parse, empty input = `{}`, non-object root throws), with a header comment noting its origin in the Greenshades `JsonEditor`; verify the project builds
- [x] 1.2 Add `JsonKeyPathEditorTests` (TUnit) covering: untouched keys keep value and order, nested create, no-change returns unchanged, duplicate add is a no-op, remove prunes emptied array then emptied parent, replace-by-index mismatch is reported, non-object intermediate throws, comments/trailing commas/non-object root rejected, BOM tolerated; verify `gsmcp test dotnet test` passes for the class
- [x] 1.3 Add `ClaudeSettingsFile.cs` (path from `ClaudeConfigDirectory.Root`, `ReadAsync` treating a missing file as empty, `EditAsync` that reads fresh, applies the edit delegate, and writes only on change via temp file + replace, UTF-8 no BOM, create folder on first write, retry once on `IOException`) and `ClaudeSettingsFileTests` against a temp directory; verify tests cover missing file not created on no-op, atomic replace leaves no temp file, read-only file surfaces an error, and failed parse leaves bytes unchanged

## 2. Auto mode model

- [x] 2.1 Add `AutoModeSettings` / `AutoModeList` snapshot types and a parser that splits each list into `IncludesDefaults` and `Entries` (non-string nodes as read-only rows) and reports a typed error for wrong-typed `autoMode` or lists; verify with `AutoModeSettingsParserTests` for each shape in the spec's "unreadable or unexpected settings" scenarios
- [x] 2.2 Add `AutoModeSettingsModel` with `Reload`, `AddEntry`, `EditEntry`, `RemoveEntry`, `SetIncludeDefaults`, `SetClassifyAllShell`, each re-reading the file, validating shape inside the edit, writing through `ClaudeSettingsFile`, and returning the fresh snapshot or an error; trim and reject blank text, and reject duplicates within a list; verify with `AutoModeSettingsModelTests` covering every scenario under "Edit list entries", "Built-in defaults toggle", "Classify all shell toggle", and "Targeted, non-destructive writes" (including an external edit between two actions and first-edit-creates-structure)

## 3. Claude Settings page

- [ ] 3.1 Add `ClaudeSettingsView` (header with the file path, rewrite note and Reload button, error banner, and a vertical stack of sections) and `AutoModeSectionView` with one editor per list (entry rows with inline edit and remove, add box, "Include built-in defaults" toggle, replacement warning), the `classifyAllShell` toggle, and the explanatory text and precedence overview from the spec; verify the app builds and, run against a scratch `MULTICLOD_DATA_DIR` and `CLAUDE_CONFIG_DIR`, every list and toggle round-trips to a temp `settings.json`
- [ ] 3.2 Disable the controls and show the error banner for load errors (invalid JSON, wrong types) and revert the displayed value after a failed write; verify manually with a comment-containing file and a read-only file that the file bytes are unchanged and the banner names the file

## 4. Rail integration

- [ ] 4.1 Add `RailSection.ClaudeSettings`, the `ClaudeSettingsRailIcon` below the Settings icon (sunburst top-left overlapping the gear bottom-right, tooltip "Claude Settings", own accent bar), the canvas host for `ClaudeSettingsView`, and a `SetRailSection` branch that hides the other panels and reloads the page on show; verify clicking between Sessions, Context/Skills, Settings and Claude Settings shows exactly one accent bar and one canvas, and that leaving and returning reloads externally edited values
- [ ] 4.2 Update the rail description in `CLAUDE.md` to include the Claude Settings entry and what it edits; verify the paragraph lists the entry and mentions that it edits only the user-level file

## 5. Final checks

- [ ] 5.1 Run the full `MultiClod.App.Tests` suite and a Debug build; verify no regressions and no new warnings
- [ ] 5.2 Manually exercise the page against a copy of a real `settings.json` (with hooks, permissions, plugins, and the existing `autoMode.environment`) in a throwaway instance; verify the diff of the file shows only the intended `autoMode` change
