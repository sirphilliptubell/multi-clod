# Proposal

## Why

The user-level `CLAUDE.md` (and the files it `@import`s) can be deleted, truncated or overwritten by tools, sync clients or mistakes, and there is currently no way to get the previous content back. A rolling history of every version the app has seen makes that loss recoverable.

## What Changes

- Add a Settings toggle, on by default, that enables automatic backups of the resolved user-level `CLAUDE.md` and its recursive `@import` tree.
- On app start, back up the current content of each file in the tree.
- While the app runs, back up a file again whenever its content changes (debounced so one save yields one backup).
- Skip a backup when the content is identical to that file's newest backup.
- Never prune: all backups are kept. Empty or truncated content is backed up like any other content; a missing file produces no backup.
- Store backups under `~/.multi-clod/backups/claude.md/` (honoring `MULTICLOD_DATA_DIR`): the top-level file as `claude.{UTC timestamp}.md`, each import in its own subfolder.

Out of scope: a restore/browse UI (restore is a manual file copy), pruning/retention settings, backups of skills, output styles or project-level `CLAUDE.md` files.

## Capabilities

### New Capabilities
- `claude-md-backups`: automatic, timestamped, deduplicated backups of the user-level `CLAUDE.md` and its `@import` tree, controlled by a persisted setting.

### Modified Capabilities

## Impact

- `Persistence/AppSettings.cs` (new `BackUpClaudeMd` bool, default true) and `Settings/SettingsView` (new toggle).
- New backup service in `Context/` using `ContextTreeBuilder`/`ClaudeConfigDirectory` for resolution and `MultiClodDataDirectory.Root` for the destination; started/stopped from `MainWindow` according to the setting.
- New unit tests alongside `ContextTreeBuilderTests`.
- Project `CLAUDE.md` description gains a line about the setting.
