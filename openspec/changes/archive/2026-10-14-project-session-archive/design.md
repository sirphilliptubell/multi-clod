# Design

## Context

The Sessions tree is `TreeNodeViewModel` nodes (project/session) persisted as a polymorphic `HierarchyNode` list in `sessions.json`. Project cost already aggregates over its whole subtree (`SubtreeCostSummary`), and drag-drop/undo go through `SessionTreeController.MoveTo` / `MoveTreeEdit`. See proposal.md.

## Goals / Non-Goals

**Goals:** reuse subtree cost roll-up and move/undo machinery; keep archive rules in one place.

**Non-Goals:** an Unarchive command (drag-out restores), archiving projects.

## Decisions

- **A dedicated `ArchiveNodeViewModel`** (not a flagged `ProjectNodeViewModel`): keeps "projects never nest" intact and gives its own template and menu. Persisted as `ArchiveHierarchyNode` (`type: "archive"`), no payload.
- **Archive is a move, not a flag on sessions**: cost aggregation and persistence work unchanged; `MoveTreeEdit` provides undo for free.
- **Flat Archive**: Archive is only offered for a session with no children (`CanArchive`), so nesting never exists in the Archive; drops into it are already rejected. This also means stopping is just the one session.
- **Stop lives in `MainWindow`** (`OnArchive`), which owns live hosts/tabs; the controller only does the tree move (`ArchiveSession`).
- **Ordering invariant in `MoveTo` and add paths**: non-archive children clamp to before the Archive.
- **Drop rules in `TryResolveDrop`**: reject archive as dragged or any target inside an archive, so a live session cannot enter without being stopped.
- **Empty Archive is removed**: `MoveTo`/`TryDelete` remove it when its last child leaves, `ArchiveSession` recreates it, and undo paths (`MoveTo`, `DeleteTreeEdit`) re-add it first - same pattern as Uncategorized. An empty Archive is also dropped on load.

## Risks / Trade-offs

- Selecting an archived session opens its tab and resumes it, leaving a running session in the Archive → accepted; the user can Stop or re-archive.
- Older app versions cannot read the `archive` node type → no migration; acceptable for a single-user desktop app with auto-update.
