# batch-start Specification

## Purpose

Lets a user bulk-create and launch many Claude Code sessions in one action by filling in an Excel
workbook (session name, optional initial prompt, optional directory, optional from/to branch)
instead of running "Add Session" one at a time.

## Requirements

### Requirement: Batch Start entry point
The system SHALL offer a "Batch Start..." action in the right-click menu of both a Project node
and a Session node, positioned directly below "Add Session..." and "Import Session...".

#### Scenario: Opening Batch Start from a Project node
- **WHEN** a user right-clicks a Project node and selects "Batch Start..."
- **THEN** the system opens the Batch Start window with an empty grid

#### Scenario: Opening Batch Start from a Session node
- **WHEN** a user right-clicks a Session node and selects "Batch Start..."
- **THEN** the system opens the Batch Start window, and every session created from it becomes a
  child of that Session node

### Requirement: Template workbook
The system SHALL let a user save a template workbook with header cells `Session Name`, `Prompt`,
`Directory`, `From Branch`, `To Branch` (in that column order) and one example data row
illustrating each optional column's expected content.

#### Scenario: Saving a template
- **WHEN** a user clicks "Save Template..." and chooses a destination
- **THEN** the system writes an `.xlsx` workbook with those exact headers and an example row to
  that location

### Requirement: Loading a workbook validates its headers
The system SHALL accept only a workbook whose first row's five cells match the template headers
exactly, and SHALL show a clear error - without changing the current grid - when they do not.

#### Scenario: Valid headers
- **WHEN** a user browses to a workbook whose header row matches the template exactly
- **THEN** the system loads its rows into the grid with no error shown

#### Scenario: Invalid headers
- **WHEN** a user browses to a workbook whose header row does not match the template exactly
- **THEN** the system shows an error identifying the problem and leaves the grid unchanged

### Requirement: Row parsing and auto-naming
The system SHALL read data rows starting at row 2 and stop at the first row where both Session
Name and Prompt are blank; a blank Directory, From Branch, or To Branch SHALL NOT stop parsing.
A row with a Prompt but a blank Session Name SHALL be auto-named `Unnamed 0`, `Unnamed 1`, and so
on, in the order such rows are encountered.

#### Scenario: Parsing stops at a fully blank row
- **WHEN** a workbook has data in rows 2-4 and row 5 has both Session Name and Prompt blank
- **THEN** the system loads only rows 2-4, ignoring row 5 and anything after it

#### Scenario: A blank Directory/branch column alone does not stop parsing
- **WHEN** a row has a non-blank Prompt but blank Directory, From Branch, and To Branch cells
- **THEN** the system still includes that row (auto-naming it, per the rule below) and continues
  reading subsequent rows

#### Scenario: Auto-naming prompt-only rows
- **WHEN** a workbook has a named row, then a row with only a Prompt, then another row with only
  a Prompt
- **THEN** the system names the unnamed rows `Unnamed 0` and `Unnamed 1` respectively, in
  encounter order, leaving the named row's name untouched

### Requirement: Loaded rows are editable
The system SHALL let a user edit every column of every loaded row before starting sessions. The
system SHALL NOT let a user add or remove rows from the grid - the row set is fixed to what was
loaded.

#### Scenario: Editing a cell
- **WHEN** a user changes a row's Session Name, Prompt, Directory, From Branch, or To Branch cell
- **THEN** the system uses the edited value for that row's validation and for starting that
  session

### Requirement: Per-row directory resolution
The system SHALL resolve each row's working directory from its own Directory cell when non-blank,
otherwise from a default directory the user can set once for the whole grid. A row with neither
a Directory cell value nor a default directory set SHALL be treated as unresolved and SHALL block
starting any session until fixed.

#### Scenario: Row-specific directory wins
- **WHEN** a row has its own Directory cell set and a default directory is also set
- **THEN** the system uses the row's own Directory for that row

#### Scenario: Falling back to the default directory
- **WHEN** a row's Directory cell is blank and a default directory is set
- **THEN** the system uses the default directory for that row

#### Scenario: No directory available
- **WHEN** a row's Directory cell is blank and no default directory has been set
- **THEN** the system blocks starting any session and indicates which row(s) need a directory

### Requirement: Missing directory handling
When a row's resolved directory does not exist on disk and that row will not become a git
worktree, the system SHALL block starting sessions unless the user checks a "Create missing
directories" option, which SHALL then create those directories before any session starts. A row
that will become a git worktree SHALL be exempt from this requirement, since creating the
worktree also creates its directory.

#### Scenario: Missing directory blocks without opting in
- **WHEN** at least one plain (non-worktree) row's resolved directory does not exist and the
  "Create missing directories" option is unchecked
- **THEN** the system blocks starting sessions

#### Scenario: Missing directory is created when opted in
- **WHEN** at least one plain row's resolved directory does not exist and the user checks "Create
  missing directories" before starting
- **THEN** the system creates that directory and proceeds to start that session

#### Scenario: A worktree-destined row is exempt
- **WHEN** a row will become a git worktree and its resolved directory does not exist yet
- **THEN** the system does not count that row toward "missing directories" and does not block on
  its account

### Requirement: Worktree creation is opt-in and repo-gated
The system SHALL offer a single toggle, applying to the whole batch, for whether rows may become
git worktrees. A row SHALL become a worktree only when that toggle is on AND the row's resolved
directory is inside a git repository; otherwise the row SHALL start as a plain session directly in
its resolved directory.

#### Scenario: Worktrees off
- **WHEN** the "use worktrees" toggle is off
- **THEN** every row starts as a plain session in its resolved directory, regardless of whether
  that directory is a git repository

#### Scenario: Worktrees on, directory is a repository
- **WHEN** the "use worktrees" toggle is on and a row's resolved directory is inside a git
  repository
- **THEN** that row becomes a git worktree when sessions are started

#### Scenario: Worktrees on, directory is not a repository
- **WHEN** the "use worktrees" toggle is on but a row's resolved directory is not inside a git
  repository
- **THEN** that row starts as a plain session directly in its resolved directory

### Requirement: From Branch validation blocks the whole batch
For a row that will become a worktree, a non-blank From Branch SHALL name a branch that already
exists in that row's repository. If any row's From Branch does not exist, the system SHALL block
starting every session in the batch, not just that row, until every From Branch is valid or blank.

#### Scenario: Valid From Branch
- **WHEN** a worktree-destined row's From Branch names a branch that exists in its repository
- **THEN** that row passes validation

#### Scenario: Invalid From Branch blocks everything
- **WHEN** any worktree-destined row's From Branch names a branch that does not exist in its
  repository
- **THEN** the system blocks starting sessions for the entire batch and identifies the offending
  row(s)

#### Scenario: Blank From Branch
- **WHEN** a worktree-destined row's From Branch is blank
- **THEN** the system uses that repository's current checked-out branch as the effective From
  Branch, and this never blocks the batch

### Requirement: To Branch reuses an existing branch or creates a new one
For a worktree-destined row, a blank To Branch SHALL default to that row's effective From Branch.
When the effective To Branch already exists as a local branch in that row's repository, the
system SHALL check out that existing branch into the new worktree; otherwise it SHALL create a
new branch with that name, based on the row's effective From Branch.

#### Scenario: Blank To Branch
- **WHEN** a worktree-destined row's To Branch is blank
- **THEN** the system uses the row's effective From Branch as the effective To Branch

#### Scenario: To Branch names an existing local branch
- **WHEN** a worktree-destined row's effective To Branch names a branch that already exists
  locally in its repository
- **THEN** the system checks out that existing branch into the new worktree, without creating a
  new branch

#### Scenario: To Branch names a new branch
- **WHEN** a worktree-destined row's effective To Branch does not name an existing local branch
  (including when it only matches a remote-only branch)
- **THEN** the system creates a new local branch with that name, based on the row's effective
  From Branch, checked out into the new worktree

### Requirement: Prompt must not contain a double-quote
The system SHALL reject, as a batch-blocking validation error, any row whose Prompt contains a
literal double-quote character.

#### Scenario: Prompt with a double-quote
- **WHEN** a row's Prompt contains a `"` character
- **THEN** the system blocks starting sessions for the entire batch and identifies the offending
  row

### Requirement: Starting sessions confirms for larger batches
The system SHALL allow starting sessions only when there is at least one row and no blocking
validation error remains. Starting 3 or fewer sessions SHALL happen immediately; starting more
than 3 SHALL first ask the user to confirm the exact number of sessions about to start.

#### Scenario: Small batch starts immediately
- **WHEN** a user clicks "Start Sessions" with 3 or fewer valid rows
- **THEN** the system starts every session without any further confirmation

#### Scenario: Large batch asks for confirmation
- **WHEN** a user clicks "Start Sessions" with more than 3 valid rows
- **THEN** the system asks the user to confirm starting that many sessions before proceeding, and
  starts nothing if the user declines

### Requirement: Starting sessions creates and launches every row
For each row, the system SHALL create a new session under the node Batch Start was opened from,
and SHALL launch it immediately rather than leaving it to be launched later. A row's non-blank
Prompt SHALL be delivered as that session's initial message on this first launch.

#### Scenario: Plain row
- **WHEN** a row does not become a worktree
- **THEN** the system creates and immediately launches a session in that row's resolved
  directory, with the row's Prompt (if any) as the session's initial message

#### Scenario: Worktree row
- **WHEN** a row becomes a worktree
- **THEN** the system creates the worktree in the background, and - once it succeeds - launches
  that session automatically with the row's Prompt (if any) as the session's initial message

#### Scenario: Worktree creation fails
- **WHEN** a worktree row's git worktree creation fails
- **THEN** the system does not launch that session, and its failure is visible the same way a
  failed single "Add Session" worktree creation is

### Requirement: Prompt text is delivered faithfully
The system SHALL deliver a row's Prompt to the launched session as equivalent text to what the
user entered, including when it contains special characters (for example `%`, `&`, `"`-adjacent
punctuation is excluded by the double-quote rule above, but other punctuation) or multiple lines.
A multi-line Prompt's line breaks SHALL be preserved as readable line-break markers in the
delivered text.

#### Scenario: Prompt with special characters
- **WHEN** a row's Prompt contains characters such as `%`, `&`, `|`, `<`, `>`, `^`, `(`, `)`, `!`
- **THEN** the launched session receives that text unchanged in meaning, with none of those
  characters altering, truncating, or redirecting the launch itself

#### Scenario: Multi-line prompt
- **WHEN** a row's Prompt spans multiple lines
- **THEN** the launched session receives the full text with each original line break preserved as
  a readable line-break marker

### Requirement: Opening with a preloaded workbook
The Batch Start window SHALL be openable with a workbook already loaded and a target project
already chosen, producing the same grid, validation and Start Sessions behavior as when the user
opens the window from a Project node's "Batch Start..." and browses to that workbook. A failure to
load the preloaded workbook SHALL be reported with the same messages as a failed browse.

#### Scenario: Preloaded workbook shows in the grid
- **WHEN** the window is opened with a valid workbook preloaded
- **THEN** the grid shows that workbook's rows and every row is validated as if browsed

#### Scenario: Preloaded workbook with bad headers
- **WHEN** the window is opened with a workbook whose headers do not match the template
- **THEN** the window shows the same header error as for a browsed file and the grid stays empty

### Requirement: Target project that does not exist yet
When Batch Start is opened for a project that has not been created yet, the system SHALL create
that project only when Start Sessions is accepted, immediately before adding the batch's sessions
under it, and SHALL leave the session tree unchanged if the window is closed without starting.

#### Scenario: Start under a not-yet-created project
- **WHEN** the window was opened for a not-yet-created project "Foo" and the user clicks Start
  Sessions
- **THEN** project "Foo" is created and the batch's sessions become its children

#### Scenario: Close without starting
- **WHEN** the window was opened for a not-yet-created project "Foo" and is closed without
  starting
- **THEN** no project "Foo" is created
