# Proposal

## Why

The Skills and Output Styles lists on the Context / Skills page are scanned once per app run (and
rescanned only when a document is saved through the in-app editors). Files added, renamed or deleted
outside the app (e.g. by Claude Code itself or a git pull) never show up until restart.

## What Changes

- Add a "Refresh" item to the right-click menu on the **Skills** group header, next to "Add new",
  that re-scans `~/.claude/skills` and rebuilds the list.
- Add a "Refresh" item to the right-click menu on the **Output Styles** group header, next to
  "Add new", that re-scans `~/.claude/output-styles` and rebuilds the list.
- The empty-state text and the header's dimmed state update to reflect the rescanned result.

## Capabilities

### New Capabilities
- `context-skills-lists`: Behavior of the personal Skills and Output Styles lists on the Context / Skills page, including their header context menus (Add new, Refresh).

### Modified Capabilities

## Impact

- `src/MultiClod.App/MainWindow.xaml` (two header context menus) and `MainWindow.xaml.cs` (two click
  handlers reusing the existing `RebuildSkillsList` / `RebuildOutputStylesList`).
- No new dependencies, no data or persistence changes. The session-scoped (repo-local) sub-panel
  menus are unchanged.
