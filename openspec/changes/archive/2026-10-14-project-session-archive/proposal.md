# Proposal

## Why

A project accumulates many finished sessions at varying nesting depths. Deleting them throws away their cost history, and leaving them clutters the tree (and keeps them one click from being relaunched). Users need a way to put finished sessions away - stopped and out of sight - while the project's total cost stays visible.

## What Changes

- New **Archive** context-menu command on a session: stops it, closes its tab, and moves it into the project's Archive. A session that still contains nested sessions (running or stopped) cannot be archived until those are archived or moved out first, so the Archive is flat - nothing nests inside it.
- New system-managed **Archive** node: a direct child of a project (never a root node), at most one per project, created on demand, always the project's last child, always collapsed (including after restart).
- The Archive and project rows show the aggregate cost of everything archived beneath them.
- Archive node cannot be renamed or dragged; nothing can be dropped into or beside it; archived sessions can be dragged back out. An Archive with nothing left in it disappears (and returns when something is next archived).
- Archived sessions do not offer Add Session / Import Session / Batch Start.
- Archiving is undoable (moves back; sessions are not restarted).
- Persisted as a new `archive` hierarchy node type in `sessions.json`.

Status: already implemented; this proposal documents the change as built.

## Capabilities

### New Capabilities
- `session-archive`: archiving sessions into a per-project Archive node, its tree behavior, cost roll-up and persistence.

### Modified Capabilities

## Impact

- `src/MultiClod.App`: `ArchiveNodeViewModel` (new), `SessionTreeController` (archive move, ordering, load/save), `Persistence/HierarchyNode.cs` (`ArchiveHierarchyNode`), `MainWindow.xaml(.cs)` (template, context menu, drag rules, key guards).
- `tests/MultiClod.App.Tests/ArchiveTests.cs`.
- `sessions.json` gains an `archive` node type; older app versions would not understand it.
