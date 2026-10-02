# Tasks

The feature shipped in commit `40b7cf6`; these tasks record that work, plus the migration steps.

## 1. Streaming git execution

- [x] 1.1 Add `GitProcess.RunStreamingAsync` (line callback to log file, cancellable); buffered `Run` unchanged for other callers
- [x] 1.2 Add `ProvisioningLogPaths` (GUID-named logs under `provisioning-logs`, best-effort delete)

## 2. Provisioning service and state

- [x] 2.1 Add `SessionProvisioningService` (Start, StartSubmoduleOnlyRetry, Cancel, Dispose, Completed event); also `StartFromRef` for Batch Start
- [x] 2.2 Add `SessionProvisioningState` and persist state, log path and recursive flag on `SessionRecord`/`SessionNodeViewModel`
- [x] 2.3 Skip working-directory validation while InProgress (`SessionValidator`); covered by `SessionValidatorTests`
- [x] 2.4 Resolve in-progress sessions on load (`SessionTreeController.Load`); covered by `SessionTreeControllerProvisioningTests`

## 3. UI

- [x] 3.1 `AddSessionDialog` returns `AddSessionIntent` and runs no git
- [x] 3.2 `MainWindow.OnAddSession` adds the Provisioning node and starts the job; tree styling uses spinner, done and error glyphs
- [x] 3.3 `ProvisioningLogWindow` plus tailer and registry (auto-open, auto-close on success, reopen from node or menu)
- [x] 3.4 "Retry Submodule Checkout" and "View Provisioning Log" context-menu items; Delete cancels a Provisioning session

## 4. Verification and migration

- [ ] 4.1 Manually verify the legacy checklist (dialog closes immediately, close window mid-run, forced submodule failure plus retry, forced worktree-add failure, delete mid-run, kill app mid-run) against a real aggregate repo
- [x] 4.2 Run `openspec validate aggregate-repo-provisioning-progress --strict` and confirm it passes
- [x] 4.3 Delete the legacy `specs/aggregate-repo-provisioning-progress.md` after its content is migrated (recoverable from git history)
