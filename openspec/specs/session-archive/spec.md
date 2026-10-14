# session-archive Specification

## Purpose

Lets users put finished sessions away under their project - stopped and collapsed out of the way - while the project's total cost remains visible.

## Requirements

### Requirement: Archive command
The Sessions tree SHALL offer an Archive command on a session that is not already archived and belongs to a project. Archiving SHALL stop that session, close its tab, and move it into its project's Archive. A session that has any nested sessions, running or stopped, SHALL NOT be archivable; its nested sessions must be archived (or moved out) first.

#### Scenario: Archive a nested leaf session
- **WHEN** the user archives a session nested below another session in a project
- **THEN** it stops, its tab closes, and it appears directly under that project's Archive

#### Scenario: Parent with nested sessions
- **GIVEN** session A contains nested session B
- **WHEN** the user opens A's context menu
- **THEN** Archive is disabled until B is archived or moved out of A

#### Scenario: Archive unavailable while worktree work is in flight
- **WHEN** the session is still provisioning or having its worktree deleted
- **THEN** Archive is disabled

#### Scenario: Already archived
- **WHEN** a session is already inside an Archive
- **THEN** Archive is not offered

### Requirement: Archive node placement and state
A project SHALL have at most one Archive node, created the first time something is archived. It SHALL be a direct child of the project, never a root node, SHALL always be the project's last child, and SHALL be collapsed by default, including on application restart.

#### Scenario: Created on first archive
- **WHEN** a session is archived in a project with no Archive
- **THEN** an Archive node is added as the project's last child, collapsed

#### Scenario: New sessions stay above the Archive
- **WHEN** a session is added to a project that has an Archive
- **THEN** the new session appears before the Archive

#### Scenario: Restart
- **WHEN** the application restarts
- **THEN** the Archive and its contents are restored, and the Archive is collapsed

### Requirement: Cost roll-up
The Archive row and its project row SHALL show the aggregate cost of all sessions beneath them, including archived ones, and archived sessions SHALL continue to be cost-tracked.

#### Scenario: Cost retained after archiving
- **WHEN** a session with recorded cost is archived
- **THEN** the project's cost badge still includes that cost

### Requirement: Archive is flat
Archived sessions SHALL sit directly under the Archive; nothing SHALL nest inside the Archive or beneath an archived session.

#### Scenario: Nest under archived session rejected
- **WHEN** the user drags a session onto an archived session
- **THEN** the drop is rejected

### Requirement: Empty Archive is hidden
An Archive with no sessions in it SHALL NOT be shown. It SHALL reappear the next time something is archived in that project, and when an undo restores something into it.

#### Scenario: Last session leaves the Archive
- **WHEN** the only archived session is dragged out, or deleted
- **THEN** the project no longer shows an Archive row

#### Scenario: Archive again
- **WHEN** a session is archived in a project whose Archive vanished
- **THEN** a new collapsed Archive appears with that session

### Requirement: Archive node restrictions
The Archive node SHALL NOT be renameable or draggable, and nothing SHALL be droppable into or beside it or its contents. Archived sessions MAY be dragged out to restore them. Archived sessions SHALL NOT offer Add Session, Import Session or Batch Start.

#### Scenario: Drop into Archive rejected
- **WHEN** the user drags a live session onto the Archive
- **THEN** the drop is rejected and the session is not stopped or moved

#### Scenario: Restore by dragging out
- **WHEN** the user drags an archived session onto a project or live session
- **THEN** it moves there

### Requirement: Archive is undoable
Archiving SHALL be undoable and redoable through the existing undo history. Undo moves the subtree back to its previous position; it does not restart stopped sessions.

#### Scenario: Undo archive
- **WHEN** the user undoes an archive
- **THEN** the subtree returns to its prior parent and position, still stopped
