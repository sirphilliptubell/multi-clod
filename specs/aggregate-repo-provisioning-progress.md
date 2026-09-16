# Spec: Background Provisioning + Progress for Aggregate-Repo Session Creation

**Status:** Designed, not yet implemented.
**Author context:** Produced from a grilling session on 2026-09-15.

---

## 1. Motivation

`AddSessionDialog` can create a git worktree and then run `git submodule update --init
[--recursive]` against it (`AddSessionDialog.xaml.cs:328-342`), for onboarding a session into an
Aggregate Repository (see `LEXICON.md`). Both steps run **synchronously on the UI thread**, fully
buffered (`GitProcess.Run`, `Git/GitProcess.cs:16`) — the dialog is frozen for however long the
recursive submodule checkout takes, with zero visible progress, and the session isn't even added to
the tree until after it's all finished.

For an aggregate repo with many/large submodules this can take minutes. We want:
- Visible progress (raw git output) while it runs.
- The dialog to close immediately; the session to appear in the tree right away, greyed out and
  unusable until provisioning finishes.
- The user to be able to close the progress window early without stopping the underlying git work.
- A clear, persistent failure indicator in the tree if it errors, with the failing output still
  inspectable after the fact.

## 2. Scope boundary

Only sessions created via `AddSessionDialog` with **"Checkout Submodules" checked** go through the
new async pipeline described below. A worktree created with that checkbox unchecked keeps today's
exact synchronous behavior (`TryCreateWorktree` called directly in `OnAddClick`, dialog blocks
briefly, session added to the tree only once it returns) — `git worktree add` alone is normally fast
enough that backgrounding it buys nothing and isn't worth the added state machine.

## 3. Confirmed design decisions (with rationale)

### 3.1 The whole pipeline is backgrounded as one unit, not just submodule checkout
Once submodule checkout is requested, both `git worktree add` *and* `git submodule update` run in
the background, in sequence, as a single provisioning job. **Rejected alternative:** keep
`worktree add` synchronous in the dialog and only background the submodule step — rejected because
it means two different failure/UX paths (dialog-modal error vs. tree-node error) for what's
conceptually one operation, and `worktree add` can itself be slow/blocking in edge cases (e.g. a
network-mounted repo).

### 3.2 `AddSessionDialog` no longer runs git itself
`OnAddClick` keeps its existing *input* validation (name non-empty, worktree name non-empty, branch
exists in `allBranches`, folder is a real git repo) but no longer calls
`TryCreateWorktree`/`TryCheckoutSubmodules`. It returns the *intent* — repo root, worktree name,
base branch, checkout-submodules + recursive flags — and closes immediately. All actual git work
happens afterward, kicked off by the caller (`MainWindow.OnAddSession`).

### 3.3 The session node appears in the tree before any git command runs
`GitWorktreeAdapter.TryCreate` already computes the worktree's path deterministically
(`repoRoot.worktrees\worktreeName`) before invoking git (`GitWorktreeAdapter.cs:24-26`), so the
`SessionNodeViewModel`/`SessionRecord` can be created immediately with that (not-yet-existing)
`WorkingDirectory`, in a new **Provisioning** state, and added to the tree right away.

### 3.4 Provisioning suppresses normal validation
`SessionValidator.Validate` (`Validation/SessionValidationProblem.cs:14`) already flags any session
whose folder doesn't exist as `WorkingDirectoryMissing`, rendered via the existing `IsInvalid`
greyed+strikethrough trigger (`MainWindow.xaml:165`). A Provisioning node's directory not existing
yet is expected, not a problem — validation must not run (or must short-circuit) while a session is
Provisioning, so it isn't misreported as "missing" for an unrelated reason.

### 3.5 Ownership/lifetime of the background job
The provisioning job is an async task owned by something app-lifetime-scoped (not the dialog, not
any viewer window) — e.g. a new `SessionProvisioningService` the app owns alongside existing
long-lived services (`SessionCostMonitorService` is the closest existing precedent for "a service
MainWindow owns for the process lifetime and feeds view-model updates into"). It survives the dialog
closing and the progress window closing. It does **not** need to survive the whole app closing —
if the app process exits mid-checkout, the job simply dies with it, same as any other child process
the app manages.

### 3.6 Recovering from an app restart mid-checkout
The Provisioning session (with its log path) is persisted to `sessions.json` as soon as it's
created, so it isn't silently lost if the app closes/crashes moments after creation. On next
startup, any session still marked Provisioning (with no actual task running behind it, since that
died with the old process) is surfaced as **Failed** rather than attempting to resume or re-supervise
the git command — treated the same as any other Provisioning failure (see 3.8/3.9). **Rejected
alternative:** actually resuming or re-supervising the git process across an app restart (e.g. via a
detached process) — rejected as significant extra machinery for a scenario (app closed mid-checkout)
that's an edge case, not a workflow to optimize for.

### 3.7 Log file: location, streaming, lifecycle
- Path: `~/.multi-clod/provisioning-logs/{sessionId}.log` (i.e. under `MultiClodDataDirectory.Root`,
  the same root `sessions.json` and `debug-*.log` already use — not a system temp dir).
- `GitProcess` needs a new streaming variant (CliWrap `PipeTarget.ToDelegate`, appending each
  stdout/stderr line to the log file as it's produced) rather than the current fully-buffered
  `ExecuteBufferedAsync` (`Git/GitProcess.cs:25-33`) used everywhere else — this streaming variant is
  additive; existing synchronous callers (worktree removal, plain worktree creation, branch
  listing, etc.) keep using the buffered `Run`.
- On success: log file deleted, log-path correlation cleared from the session node/record — nothing
  left to view.
- On failure: log file retained. Cleaned up only when the session itself is deleted, or replaced
  when a retry produces a new log.

### 3.8 The progress window and the "click a tree node to see its log" viewer are the same window
There is exactly one log-viewing window, a live file tailer modeled on the existing
`TranscriptFileTailer` (`SessionLog/Tailing/TranscriptFileTailer.cs`) — same debounced
`FileSystemWatcher` + backstop-poll approach, adapted for plain-text lines instead of JSONL. It is:
- **Auto-opened** immediately after `AddSessionDialog` closes (this is "the status window").
- **Closable at any time** without affecting the background job — the window and the job are fully
  decoupled; the window just tails whatever file path is on the session node, so closing it is
  purely "stop watching," never "cancel."
- **Auto-closed** the moment the job finishes successfully (if still open).
- **Reopenable** at any time by clicking the tree node, as long as a log path is still correlated to
  it (i.e. while Provisioning, or after a submodule-checkout failure — see 3.9).
- Left open (not force-closed) if the job fails while the window is open, so the failure is visible
  in place.

### 3.9 Failure severity: two different outcomes, not one
- **Submodule checkout failed, but `worktree add` succeeded** (non-blocking warning): the worktree
  is a real, usable folder — same reasoning as the *existing* comment in `OnAddClick`
  (`AddSessionDialog.xaml.cs:334-337`) that a submodule failure "doesn't invalidate the worktree."
  The session becomes fully launchable immediately; it just carries a persistent warning:
  - Icon: reuse the existing `ErrorGlyph` (crimson circle + "!", `MainWindow.xaml:154-158`),
    latching the same way `SessionActivity.Error`/`Done`/`NeedsInput` already latch until the user
    re-selects the node (`SessionNodeViewModel.ClearLatchedActivity`).
  - Clicking the node reopens the retained log.
  - New right-click action **"Retry Submodule Checkout"**: re-runs just
    `git submodule update --init [--recursive]` against the existing worktree, reusing the same
    log-viewer mechanism (new log file for the new attempt).
- **`worktree add` itself failed** (blocking): nothing was created, so there's no folder to launch
  into. Rather than inventing a fourth tree state, this reuses the *existing*
  `IsInvalid`/`WorkingDirectoryMissing` case (`Validation/SessionValidationProblem.cs:8`,
  greyed+strikethrough) — the only addition is that the log path stays correlated so clicking the
  node explains *why* the folder is missing. No retry is offered (retrying the same worktree
  name/branch would likely hit the same git error, e.g. "branch already exists") — the only action
  is Delete, then re-run Add Session with corrected inputs.

### 3.10 Visual states reuse existing glyph vocabulary — no new glyphs
| State | Text | Icon | Launch |
|---|---|---|---|
| Provisioning (in progress) | Grey (`SecondaryForeground`) | Existing `StatusSpinner` (`MainWindow.xaml:172-186`, today used for `IsStarting`) in place of the status dot | Blocked |
| Provisioning succeeded | Normal | Existing `DoneGlyph` checkmark (`MainWindow.xaml:136-139`), latches until re-selected | Enabled |
| Submodule checkout failed | Normal | Existing `ErrorGlyph` (`MainWindow.xaml:154-158`), latches until re-selected | Enabled |
| `worktree add` failed | Grey + strikethrough (existing `IsInvalid` trigger, `MainWindow.xaml:165`) | none new | Blocked (existing invalid-session behavior) |

### 3.11 Interactions while Provisioning
- **Click/select**: opens the live log viewer (reopens the same auto-opened window if still running
  its watcher, or starts a fresh tail if the window was closed).
- **Launch**: blocked — this is the entire meaning of "disabled" here.
- **Delete**: allowed, and acts as **cancel** — kills the in-flight git process, deletes any partial
  worktree directory and the log file, removes the tree node/record entirely. This matters because
  otherwise a user who picked the wrong branch/repo is stuck waiting out a long checkout they
  already know they don't want.

## 4. Data model changes

- `SessionRecord` (`Persistence/SessionRecord.cs`): add a nullable provisioning-state field (e.g.
  `ProvisioningState? Provisioning` capturing {InProgress, SubmoduleCheckoutFailed,
  WorktreeAddFailed} + the correlated log path), additive/nullable so old `sessions.json` files
  deserialize unaffected, mirroring how `DetectedTitle`/`LastActivity` were added
  (`Persistence/SessionRecord.cs:19-32`).
- `SessionNodeViewModel`: new properties surfacing that state to XAML bindings (e.g.
  `IsProvisioning`, `ProvisioningFailureKind`, `ProvisioningLogPath`), following the same
  `RaisePropertyChanged` conventions already used for `IsInvalid`/`IsHollow`/`IsStarting`.

## 5. New/changed components

- **`GitProcess`**: add a streaming execution path (line callback → log file) alongside the existing
  buffered `Run`.
- **`SessionProvisioningService`** (new): owns in-flight provisioning tasks keyed by session id;
  runs `worktree add` → (if requested) `submodule update`; writes to the log file; on completion
  updates the `SessionRecord`/`SessionNodeViewModel` and deletes or retains the log per 3.7; exposes
  the "Retry Submodule Checkout" and "Cancel" (used by Delete) operations.
- **Provisioning log viewer window** (new, e.g. `ProvisioningLogWindow`): live file tailer built on
  an adapted `TranscriptFileTailer`, auto-opened/reopened per 3.8.
- **`AddSessionDialog`**: strip the git-execution branch out of `OnAddClick`; return intent instead.
- **`MainWindow.OnAddSession`**: after the dialog returns, create the Provisioning session node
  immediately and hand it to `SessionProvisioningService`, then auto-open the log viewer.
- **`SessionValidator`**: short-circuit for Provisioning nodes (3.4).
- **Startup/session-load path**: any session loaded from `sessions.json` still marked
  `InProgress` is normalized to `WorktreeAddFailed`-or-`SubmoduleCheckoutFailed`-as-appropriate
  (per 3.6) — needs a rule for which of the two if we can't tell; simplest: always surface as the
  blocking `WorktreeAddFailed`-style (safer default, since we don't know if the worktree ever
  finished) unless the worktree directory demonstrably exists on disk, in which case treat it as the
  non-blocking submodule-failure case.

## 6. Open questions / deferred

- Exact wording/placement of the "Retry Submodule Checkout" context-menu item relative to existing
  session context-menu items — left to implementation.
- Whether the log viewer window should show a distinct visual cue for "still tailing" vs. "finished/
  failed, static content" (e.g. dim a "Live" badge) — left to implementation, not a design fork.
- Multiple concurrent provisioning sessions are naturally supported (independent log paths, one
  window each) but haven't been manually tested for UI clutter if several are kicked off at once.

## 7. Verification

- Create an aggregate-repo session with submodules checked; confirm the dialog closes immediately,
  the tree shows a greyed/spinner node right away, and the log window streams real git output.
- Close the log window early; confirm the checkout keeps running and the node updates on completion
  without the window open.
- Force a submodule-checkout failure (e.g. bad `.gitmodules` URL); confirm the node becomes
  launchable with the warning icon, the log is retained, and "Retry Submodule Checkout" works.
- Force a `worktree add` failure (e.g. branch name collision); confirm the node renders via the
  existing invalid/greyed+strikethrough state, has no retry option, and Delete removes it cleanly.
- Delete a session mid-Provisioning; confirm the git process is killed and no orphaned worktree
  directory or log file is left behind.
- Kill the app process mid-Provisioning; relaunch; confirm the session surfaces as Failed rather
  than hanging or silently vanishing.
