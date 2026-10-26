# Tasks

## 1. Skills refresh

- [x] 1.1 Add a "Refresh" `MenuItem` after "Add new" in the `SkillsGroupHeader` context menu in `MainWindow.xaml`, with a `Click` handler in `MainWindow.xaml.cs` that calls `RebuildSkillsList()`; verify by building and, in a Debug instance with `MULTICLOD_DATA_DIR` set, adding a skill folder under `~/.claude/skills` externally then choosing Refresh and seeing it appear

## 2. Output Styles refresh

- [x] 2.1 Add a "Refresh" `MenuItem` after "Add new" in the `OutputStylesGroupHeader` context menu with a handler calling `RebuildOutputStylesList()`; verify by adding/removing a file under `~/.claude/output-styles` externally and seeing the list, empty text and header dimming update after Refresh
- [x] 2.2 Verify Refresh with unsaved edits open in the skill/output style editor leaves the editor content intact and shows no prompt
