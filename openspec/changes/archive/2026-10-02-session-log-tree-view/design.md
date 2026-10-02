# Design

## Context

Migrated from the legacy design doc `specs/session-log-tree-view.md` (design session 2026-07-17),
implemented in commit `a2f7172`. See proposal.md for motivation and `specs/session-log-tree-view/spec.md`
for requirements.

### Claude Code log structure the design relies on

- A session is `<sessionId>.jsonl`; subagents live flat in a sibling `<sessionId>/subagents/` folder as
  `agent-<id>.jsonl` plus `agent-<id>.meta.json` (`agentType`, `description`, `toolUseId`,
  optional `parentAgentId`, `spawnDepth`). Hierarchy is expressed only through the meta, never the folders.
- Forward link: the parent's `Agent`/`Task` `tool_use` id; the next `tool_result` carries
  `toolUseResult.agentId`. Reverse link: child meta `toolUseId` equals that `tool_use` id.
- Subagents can spawn subagents (`spawnDepth >= 2`, `parentAgentId` names the parent).
- A foreground parent logs nothing between spawn and result; a background parent keeps logging. The
  layout needs no special case because this difference is already in the data.

## Goals / Non-Goals

**Goals:** show spawn lineage, concurrency and result return for a whole run on one canvas.

**Non-Goals:** live updating, viewport virtualization, a dedicated background-concurrency band.

## Decisions

- **Window-level mode swap** via visibility; List stays untouched and preserves its state. Rejected:
  putting the toggle inside `TranscriptViewerControl`, since Tree is cross-source.
- **One box per row VM** from a per-agent `TranscriptRowFactory`, reusing parsing. The factory merges
  tool_use and tool_result into one VM, so the builder synthesizes a `SubagentReturn` box at the
  result line, filtering to `tool_use_id` values that are known spawn ids.
- **Structural (ordinal) layout, not timestamp-proportional**: avoids large idle gaps and relies only
  on file order (a result always follows its spawn).
- **Depth-based lane packing** (interval partitioning) instead of one column per agent, to avoid
  horizontal sprawl for many sequential subagents.
- **Connectors** drawn in a single `OnRender` overlay (non-interactive, cheap); fixed palette for
  multi-child spawns.
- **Detail pane docked right**, reusing the app-wide row `DataTemplate`s. Rejected: inline expansion,
  which fights zoom/pan. The copy `CommandBinding` must be re-registered in the Tree host.
- **Snapshot plus manual refresh**, not live: continuous relayout would be unusable while panning and
  needs N tailers; List already covers live watching.
- **Zoom via `RenderTransform` and `ScrollViewer` offsets** so text stays crisp and the pan clamp is
  automatic; zoom-in capped at 1.0, floor at fit scale (min about 0.05).
- **Depth from the resolved parent chain** (`parent.Depth + 1`), meta `spawnDepth` only as a fallback.
- **Orphans** are rendered unlinked at depth 1 rather than dropped; in-progress children omit the return arrow.

### Divergences from the legacy design (as implemented)

- The window has three mode buttons (List, Tree, Costs) rather than a single List/Tree toggle, because
  the Costs view was added later (commit `0e8147f`).
- The legacy doc lists double-click on empty space as a reset gesture. The code has only the
  "Reset view" button.
- Viewport culling was not added.

## Risks / Trade-offs

- [No virtualization] -> very large sessions may feel slow; add culling by visible rect if that shows up.
- [Metrics (box size, gaps, zoom step) were never pinned] -> tuned in code, not specified here.
- [Detail pane shares `IsExpanded` with the List's row VM] -> harmless since only one body is visible.
- Deferred: a shaded band or distinct arrow colors for background concurrency, only if the emergent spacing reads ambiguously.
