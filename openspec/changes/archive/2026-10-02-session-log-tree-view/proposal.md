# Proposal

## Why

The Session Log window originally showed one transcript source at a time as a flat list, so there
was no way to see how a main session and its subagents relate: who spawned whom, what ran
concurrently versus blocked, and where results returned. A Tree view was added to answer this and is
already implemented (commit `a2f7172`). Its only durable description is the legacy design document
`specs/session-log-tree-view.md`; this change migrates it into OpenSpec.

## What Changes

- Record the shipped Tree view behavior as a new `session-log-tree-view` capability (no code change).
- Carry the log-format findings, layout algorithm and rejected alternatives into `design.md`, noting
  where the implementation diverged from the original design.
- Delete the legacy `specs/session-log-tree-view.md` once migrated.

## Capabilities

### New Capabilities
- `session-log-tree-view`: a zoom/pan graph view of a session and all its (nested) subagents, with
  structural row layout, spawn and return connectors, a detail pane, and snapshot-plus-refresh updates.

### Modified Capabilities

## Impact

- Docs only: adds `openspec/changes/session-log-tree-view/**`, removes `specs/session-log-tree-view.md`.
- No source changes. Implementation lives in `src/MultiClod.App/SessionLog/Tree/`, with additive edits
  to `Rendering/ToolCallRowViewModel.cs`, `Rendering/TranscriptRowFactory.cs` and `SessionLogWindow.xaml(.cs)`.
