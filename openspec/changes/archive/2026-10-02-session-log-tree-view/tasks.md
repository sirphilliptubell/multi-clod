# Tasks

The feature shipped in commit `a2f7172`; these tasks record that work, plus the migration steps.

## 1. Data model and graph building

- [x] 1.1 Expose `ToolUseId` on `ToolCallRowViewModel` and pass it from `TranscriptRowFactory`
- [x] 1.2 Add `AgentMeta`/`AgentMetaReader` (tolerant of missing fields); covered by `AgentMetaReaderTests`
- [x] 1.3 Add `TreeGraph`, `AgentNode`, `BoxNode` and `TreeGraphBuilder` (spawn and synthesized return boxes, orphan handling, depth from parent chain); covered by `TreeGraphBuilderTests`

## 2. Layout and rendering

- [x] 2.1 Add `TreeLayoutEngine` (row assignment, lane packing, pixel extents); covered by `TreeLayoutEngineTests`
- [x] 2.2 Add `ConnectorOverlay` (spawn and return connectors) and `TreeBoxStyles.xaml` with `BoxTypeWordConverter`
- [x] 2.3 Add `SessionTreeView` (canvas, zoom/pan, selection, right detail pane, copy binding, Show all events, Reset view)

## 3. Window integration and refresh

- [x] 3.1 Add the mode switch to `SessionLogWindow` (Tree body hidden alongside List, which is unchanged)
- [x] 3.2 Add `TreeSnapshotWatcher` and the "New entries - Refresh" banner with view preservation; covered by `TreeSnapshotWatcherTests`

## 4. Verification and migration

- [ ] 4.1 Manually verify the legacy checklist (foreground and background spawns, depth-2 nesting, lane reuse, selection and copy, zoom/pan limits, refresh banner, orphan and in-progress cases) in a Debug build against real sessions
- [ ] 4.2 Decide whether to add the double-click-to-reset gesture the legacy doc described, or drop it from the design
- [x] 4.3 Run `openspec validate session-log-tree-view --strict` and confirm it passes
- [x] 4.4 Delete the legacy `specs/session-log-tree-view.md` after its content is migrated (recoverable from git history)
