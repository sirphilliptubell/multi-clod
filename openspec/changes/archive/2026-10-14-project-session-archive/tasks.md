# Tasks

## 1. Model and persistence

- [x] 1.1 Add `ArchiveNodeViewModel` (collapsed by default, subtree cost) and `ArchiveHierarchyNode`; load/save in `SessionTreeController`; verified by `ArchiveTests.Archive_RoundTripsThroughStore_AndLoadsCollapsed`
- [x] 1.2 Add `SessionTreeController.ArchiveSession`, `FindArchiveProject`, and keep-Archive-last ordering in add/`MoveTo`; verified by `ArchiveTests.ArchiveSession_CreatesCollapsedArchiveLastUnderProject`

## 2. UI behavior

- [x] 2.1 Add Archive tree template, Archive context-menu command (stop + close tab + move, undoable, disabled while the session has children or worktree work is in flight), and hide Add/Import/Batch for archived sessions; verified by building the app
- [x] 2.2 Block rename/drag of Archive and drops into/beside it in `TryResolveDrop` and `OnTreeKeyDown`; verified by building the app

## 3. Empty Archive hidden

- [x] 3.1 Remove the Archive when emptied (move-out, delete, load) and restore it on undo; verified by `ArchiveTests.Archive_DisappearsWhenEmptied_AndReturnsOnUndo`

## Workflow follow-up

- Manually exercise the context menu, drag rules and collapse-on-restart in a throwaway instance (`MULTICLOD_DATA_DIR`).
- Archive the change once reviewed.
