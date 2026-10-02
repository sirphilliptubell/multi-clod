# Design

## Context

Migrated from the legacy design doc `specs/aggregate-repo-provisioning-progress.md` (grilling session
2026-09-15), which was implemented in commit `40b7cf6`. See proposal.md for motivation. Requirements
are in `specs/aggregate-repo-provisioning/spec.md`.

## Goals / Non-Goals

**Goals:** non-blocking worktree + submodule creation, visible progress, persistent failure signals.

**Non-Goals:** resuming git across an app restart; backgrounding plain `worktree add` without submodules.

## Decisions

- **Whole pipeline backgrounded as one unit** (worktree add + submodule update), not just submodules.
  Rejected: sync `worktree add` + async submodules, because it yields two failure/UX paths for one
  operation and `worktree add` can itself be slow (e.g. network-mounted repo).
- **Dialog returns intent, runs no git** (`AddSessionIntent`); `MainWindow.OnAddSession` creates the
  node and starts the job. Input validation stays in the dialog.
- **Node created before git runs**, using the deterministic path from `GitWorktreeAdapter`.
- **Job owned by app-lifetime `SessionProvisioningService`**, keyed by session id; closing dialog or
  log window never cancels it. Dispose (app exit) cancels, which kills git.exe.
- **No resume across restart.** Rejected: detached/re-supervised git process, too much machinery for an edge case.
- **Streaming `GitProcess.RunStreamingAsync`** (CliWrap `PipeTarget.ToDelegate` into the log); the
  buffered `Run` stays for all other callers.
- **One log window** (`ProvisioningLogWindow`, tailer adapted from `TranscriptFileTailer`) serves both
  the live status view and later "view log"; window and job are fully decoupled.
- **Two failure severities** so a usable worktree is never blocked by a submodule error; a failed
  `worktree add` reuses the existing invalid state instead of inventing a new tree state. No retry for
  the latter (same inputs would likely fail again).
- **Reuse existing glyphs** (spinner, done, error, invalid styling); no new visuals.
- **Delete doubles as cancel** so a wrong choice is not stuck behind a long checkout.

### Divergences from the legacy design (as implemented)

- `SessionProvisioningState` has only `None`, `InProgress`, `SubmoduleCheckoutFailed`. A `worktree add`
  failure resets to `None` and is identified by retained log path + `WorkingDirectoryMissing`.
- Log files are named with a fresh GUID per attempt (not the session id) so a retry never contends
  with a viewer that still holds the old file open.
- Restart recovery rule: in-progress + directory exists -> `SubmoduleCheckoutFailed`, else `None`
  (see `SessionTreeController.Load`).
- `SessionRecord` also persists `ProvisioningCheckoutRecursive` so retry reuses the original flag.
- Batch Start adds `StartFromRef` on the same service (checks out an existing local branch or creates one).

## Risks / Trade-offs

- [Several concurrent provisioning sessions each open a window, which may clutter the UI] -> not manually tested; revisit if it becomes a problem.
- [A locked log file cannot be deleted] -> deletion is best-effort and the file is left behind.
- Open: whether the log window should visually distinguish "still tailing" from "finished" (not a design fork).
