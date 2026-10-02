# Proposal

## Why

Creating a session in an Aggregate Repository (worktree + `git submodule update --init`) used to
run synchronously on the UI thread with no visible progress, freezing the dialog for minutes. The
feature that fixes this (background provisioning with live progress) is already implemented, but its
only durable description is a legacy design document at `specs/aggregate-repo-provisioning-progress.md`.
This change migrates that document into OpenSpec so the behavior is recorded as a capability spec
and the design rationale lives in `design.md`.

## What Changes

- Record the shipped behavior as a new `aggregate-repo-provisioning` capability (no code change).
- Carry the legacy spec's rationale and rejected alternatives into `design.md`, noting where the
  implementation deliberately diverged from the original design.
- Delete the legacy `specs/aggregate-repo-provisioning-progress.md` once migrated.
- Note: Batch Start (`StartFromRef`) reuses the same provisioning pipeline; it is covered here only
  as far as it shares provisioning behavior.

## Capabilities

### New Capabilities
- `aggregate-repo-provisioning`: background `git worktree add` + submodule checkout for new
  sessions, with a Provisioning tree state, live log viewer, failure severities, retry, cancel via
  delete, and restart recovery.

### Modified Capabilities

## Impact

- Docs only: adds `openspec/changes/aggregate-repo-provisioning-progress/**`, removes `specs/aggregate-repo-provisioning-progress.md`.
- No source, API, or dependency changes. Implementation lives in `src/MultiClod.App/Provisioning/`,
  `Git/GitProcess.cs`, `SessionTreeController.cs`, `MainWindow.xaml(.cs)`.
