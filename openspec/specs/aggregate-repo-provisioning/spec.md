# aggregate-repo-provisioning Specification

## Purpose
Lets a user create a session backed by a new git worktree (optionally with submodules checked out)
without blocking the UI, showing live git output and surfacing failures persistently in the session tree.

## Requirements

### Requirement: Submodule checkout runs as a background provisioning job
When a session is created with a new worktree and "Checkout Submodules" selected, the system SHALL
run `git worktree add` followed by `git submodule update --init` (recursively when requested) as a
single background job, and the Add Session dialog SHALL close immediately without running git itself.

#### Scenario: Dialog closes immediately
- **WHEN** the user confirms Add Session with a worktree and Checkout Submodules selected
- **THEN** the dialog closes right away and the UI remains responsive while git runs

#### Scenario: Worktree without submodules stays synchronous
- **WHEN** the user creates a worktree with Checkout Submodules unchecked
- **THEN** the worktree is created synchronously and the session is added to the tree only after it returns

### Requirement: Session appears in the tree in a Provisioning state
The system SHALL add the session to the tree before any git command runs, using the worktree's
deterministic path, shown greyed with a spinner in place of the status dot, and SHALL block launching
it. The session SHALL NOT be reported as having a missing working directory while Provisioning.

#### Scenario: Node shown immediately
- **WHEN** provisioning starts
- **THEN** the session node is visible greyed with a spinner and cannot be launched

#### Scenario: No false "missing directory" problem
- **WHEN** a Provisioning session's directory does not exist yet
- **THEN** no validation problem is reported for it

### Requirement: Live provisioning log viewer
The system SHALL stream raw git output to a log file under the data directory's `provisioning-logs`
folder and show it live in a single log window that auto-opens when the dialog closes. Closing the
window SHALL NOT stop the job. The window SHALL auto-close on success, remain open on failure, and be
reopenable by selecting the node while a log is correlated to it.

#### Scenario: Closing the window keeps the job running
- **WHEN** the user closes the log window mid-checkout
- **THEN** git keeps running and the node updates on completion

#### Scenario: Selecting a Provisioning node opens its log
- **WHEN** the user selects a Provisioning node
- **THEN** the log window opens (or focuses) and tails the log

#### Scenario: Success cleans up
- **WHEN** provisioning succeeds
- **THEN** the log file is deleted, the log path is cleared, an open log window closes, and a done checkmark latches until the node is re-selected

### Requirement: Submodule checkout failure is a non-blocking warning
If `git worktree add` succeeded but submodule checkout failed, the system SHALL leave the session
launchable, show the error glyph (latching until re-selected), retain the log, and offer a
"Retry Submodule Checkout" action that re-runs only the submodule update against the existing worktree
with a fresh log.

#### Scenario: Warning and retry
- **WHEN** submodule checkout fails
- **THEN** the node is launchable with a warning glyph, its log is viewable, and Retry Submodule Checkout is offered

### Requirement: Worktree creation failure is a blocking failure
If `git worktree add` fails, the system SHALL show the session in the existing invalid state
(greyed, struck through, launch blocked), retain the log so the reason is viewable, and SHALL NOT
offer a retry.

#### Scenario: Worktree add fails
- **WHEN** `git worktree add` exits non-zero
- **THEN** the node renders as invalid, its log is viewable, and only Delete is available as recovery

### Requirement: Deleting a Provisioning session cancels it
Deleting a session that is still Provisioning SHALL kill the in-flight git process, remove any
partial worktree directory and the log file, and remove the node and its record.

#### Scenario: Delete mid-checkout
- **WHEN** the user deletes a Provisioning session
- **THEN** git is terminated and no worktree directory or log file remains

### Requirement: Provisioning survives persistence but not process exit
The system SHALL persist a Provisioning session as soon as it is created. A session still marked
in-progress when the app starts SHALL be resolved to a failure state rather than resumed: a
submodule-checkout warning if its worktree directory exists, otherwise a blocking failure.

#### Scenario: App killed mid-provisioning
- **WHEN** the app restarts with a session persisted as in-progress
- **THEN** the session is shown as failed (warning if the directory exists, invalid otherwise), not hung or missing
