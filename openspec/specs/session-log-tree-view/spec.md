# session-log-tree-view Specification

## Purpose
Lets a user inspect a whole Claude Code run, the main session plus every nested subagent, on one
zoom/pan canvas that shows spawn relationships, concurrency and result returns at a glance.

## Requirements

### Requirement: Tree mode in the Session Log window
The Session Log window SHALL offer a Tree mode that replaces the entire window body with a single
full-width canvas and no source list. Switching back to List mode SHALL preserve the List's selected
source and scroll position.

#### Scenario: Switching modes
- **WHEN** the user switches from List to Tree and back
- **THEN** Tree shows the full-run canvas, and List returns exactly as it was

### Requirement: One box per rendered transcript entry
The Tree SHALL render each agent as a column with one box per rendered transcript row in file order,
showing a category glyph, a short type word and the entry's cost badge. System-meta rows SHALL be
shown only when "Show all events" is enabled, and toggling it SHALL rebuild the layout.

#### Scenario: Minimal box content
- **WHEN** the Tree renders a user, assistant or tool-call entry
- **THEN** its box shows the glyph, type word and cost badge only

#### Scenario: Show all events rebuilds layout
- **WHEN** the user toggles "Show all events"
- **THEN** boxes are re-laid out and the current zoom and viewport are preserved

### Requirement: Structural row layout
Each entry SHALL occupy one row in its agent's column. A subagent's first box SHALL be placed on the
same row as the parent box that spawned it, to its right. The parent box that collects the child's
result SHALL be placed strictly below the child's last box. No other spacing SHALL be added.

#### Scenario: Foreground subagent
- **WHEN** a parent spawns a foreground subagent and blocks until it returns
- **THEN** the parent's column is blank beside the child and its result box sits just below the child's last box

#### Scenario: Background subagent
- **WHEN** a parent keeps logging while a background subagent runs
- **THEN** the parent's boxes appear beside the child and only the result box is pushed below the child's last box

### Requirement: Lane packing by depth
A subagent SHALL use the leftmost column at its depth that is free for its vertical span. Sequential
subagents SHALL reuse a column, concurrent siblings SHALL get adjacent columns, and deeper agents
SHALL always sit further right. Depth SHALL derive from the resolved parent chain, with the metadata
depth used only as a fallback.

#### Scenario: Sequential subagents share a lane
- **WHEN** a session spawns many subagents one after another
- **THEN** they occupy a single subagent column

#### Scenario: Nested subagent
- **WHEN** a subagent spawns its own subagent
- **THEN** the nested agent appears one column further right than its parent

### Requirement: Spawn and return connectors
The Tree SHALL draw a connector from each spawning box to the child's first box and an arrow from the
child's last box to the parent's result box. Multiple children spawned from one box SHALL use offset,
distinctly colored connectors. A child with no result yet SHALL have no return arrow.

#### Scenario: In-progress child
- **WHEN** a subagent has not yet returned a result
- **THEN** its column is drawn with a spawn connector and no return arrow

### Requirement: Orphan agents stay visible
A subagent whose metadata is missing, or whose spawn id matches no spawning box, SHALL be drawn as an
unlinked depth-1 column with a muted style and no connectors. It SHALL NOT be dropped.

#### Scenario: Missing metadata
- **WHEN** an agent transcript has no readable metadata file
- **THEN** it appears as an unlinked depth-1 column

### Requirement: Selection and detail pane
Selecting a box SHALL highlight it and show the full entry (body, source JSON, copy action) in a
resizable pane docked to the right. Only one box SHALL be selected at a time.

#### Scenario: Select a box
- **WHEN** the user clicks a box
- **THEN** it is highlighted and the detail pane shows its full content, and copying its JSON works

### Requirement: Zoom and pan
Mouse wheel SHALL pan vertically, Shift+wheel horizontally, Ctrl+wheel SHALL zoom anchored at the
cursor, and dragging SHALL pan. Zoom SHALL NOT exceed 100% and SHALL NOT go below the scale that fits
the whole graph (hard floor about 5%). Panning SHALL NOT go above or left of the origin. A "Reset view"
control SHALL return to 100% at the origin.

#### Scenario: Zoom limits
- **WHEN** the user zooms in past 100% or out past the fit scale
- **THEN** the zoom stays clamped within those limits

### Requirement: Snapshot with manual refresh
The Tree SHALL be built from disk when entered and SHALL NOT update live. When new content is
detected it SHALL show a "New entries - Refresh" banner, and refreshing SHALL rebuild the graph while
preserving zoom, viewport and the selected box when it still exists.

#### Scenario: New entries arrive
- **WHEN** the session appends entries while Tree mode is open
- **THEN** the banner appears, the layout does not change until refresh, and refresh keeps the current view
