# Design

## Context

See proposal.md for motivation. Relevant existing machinery this reuses rather than duplicates:
- `AddSessionDialog`/`WorktreeSectionModel`/`GitRepositoryAdapter`/`GitWorktreeAdapter` - the
  single-session "Add Session" worktree flow (repo/branch detection, `git worktree add`).
- `SessionProvisioningService` - the async `git worktree add` → `git submodule update` background
  pipeline, already used by Add Session's "Checkout Submodules" path so the dialog never blocks
  the UI thread on git.
- `MainWindow.LaunchSession` - builds the single raw command-line string passed to `cmd.exe /c`
  that starts a `claude` process (no argv array anywhere in that pipeline - everything downstream
  of this string is reparsed by both cmd.exe's own tokenizer and the target process's CRT-style
  argv unquoting).

## Goals / Non-Goals

**Goals:**
- Reuse the existing session-creation/provisioning/launch machinery rather than a parallel path,
  so batch-created sessions behave identically to one created through "Add Session" once running.
- Keep the existing single-session "Add Session" flow completely unaffected.

**Non-Goals:**
- A fully general-purpose cmd.exe/CreateProcess argument escaper covering every possible input
  (notably: a literal embedded double-quote in the Prompt is rejected rather than escaped - see
  Decisions).
- Changing how `aggregate-repo-provisioning`'s existing single-session requirements behave.

## Decisions

**ClosedXML for the `.xlsx` template (vs. MiniExcel / NPOI / EPPlus).** MIT-licensed, and its
high-level cell API (`sheet.Cell(row, col).Value = ...`, `GetString()`) fits a simple 2-5 column
read/write without the lower-level ceremony of MiniExcel or NPOI, or EPPlus's non-free commercial
license.

**`BatchStartRowViewModel` as a plain `INotifyPropertyChanged` class, not records.** Grid cells
bind directly to it and need to be two-way editable with live recomputation of derived state
(resolved directory, repo detection, effective branches) - a record's immutability would require
replacing the whole collection item on every keystroke, defeating `DataGrid`'s normal in-place
editing and losing cell focus.

**Caching repo/branch detection in `BatchStartPlanningModel`, keyed by resolved directory /
repo root.** `GitRepositoryAdapter`/`WorktreeSectionModel` shell out to `git.exe` synchronously
(blocking, matching `AddSessionDialog`'s existing single-folder usage) - fine for one folder, but
a batch of many rows commonly sharing one default directory would otherwise re-run the same git
commands once per row on every revalidation. The cache is cleared and rebuilt on `RevalidateAll`
(workbook load, default-directory change, worktree-toggle change) and updated incrementally by
`RevalidateRow` for a single edited cell.

**A new `SessionProvisioningService.StartFromRef`, not a modified `Start`, and no
`IGitWorktree.TryCreateFromRef`.** `Start` always creates a brand-new branch (`-b`) and is the
one single-session "Add Session" already relies on - behavior-preserving, so it stays untouched.
`StartFromRef` is an additive sibling (sharing a renamed `RunPipelineAsync` helper for the
submodule/log/completion plumbing) that can instead check out an existing local branch. An
`IGitWorktree.TryCreateFromRef` was added during implementation to parallel `IGitWorktree.TryCreate`,
then removed once it became clear `SessionProvisioningService` never routes through `IGitWorktree`
at all (it always built its git args directly via `GitProcess`, even before this change) - keeping
it would have been an unused, untested second path to the same behavior.

**Worktree folder name is the effective To Branch, slugified.** There's no separate "worktree
name" field in the batch grid (unlike `AddSessionDialog`'s own `WorktreeNameBox`), and a git
branch name can contain characters invalid in a single Windows path segment (e.g. `feature/foo`).
The branch name used in `git worktree add` is the real, unmodified To Branch; only the computed
worktree folder path uses the slug.

**To Branch "already exists" is checked against local branches only.** A remote-only match isn't
treated as "existing" for the reuse-vs-create decision - checking it out directly would leave the
new worktree in a detached-HEAD state, which isn't what "reuse an existing branch" should mean
for this feature. This is a deliberate simplification: such a branch is instead created fresh,
based on the row's effective From Branch.

**Auto-launch-after-provisioning is new, batch-only behavior, not a change to the existing
Provisioning flow.** A single "Add Session" worktree session has always just sat available once
provisioning succeeds, launched only when the user next selects it. Batch Start needs to launch
immediately (so a Prompt is delivered promptly) without changing that existing behavior, so the
auto-launch hook lives entirely behind a `pendingAutoLaunchPrompts` dictionary keyed by session
id, populated only by `OnBatchStart` and consumed (then removed, on every outcome including
failure) only by `OnProvisioningCompleted`'s existing success/failure branches.

**Prompt delivery via trailing CLI argument, escaped for both cmd.exe and CRT argv parsing -
algorithm verified empirically, not assumed.** `LaunchSession`'s `CommandLine` is one raw string
passed verbatim to `CreateProcess` via `cmd.exe /c <command>` (confirmed via the terminal
control's `ProcessFactory`/`ConPtyConnection` - there is no argv array anywhere in this pipeline).
Before writing `CommandLineArgumentEscaper`, its exact algorithm was validated against a
throwaway argv-echoing helper launched the same way real sessions are, rather than trusted from
general cmd.exe escaping folklore:
- Double-quoting alone already neutralizes `& | < > ( ) !` as literal text inside the argument -
  cmd.exe's operator recognition respects quote state, so none of those need caret-escaping
  (an earlier draft of this algorithm caret-escaped them unconditionally; that was proven both
  unnecessary and actively wrong, since caret is inert inside quotes and would just insert a
  stray literal caret character into the delivered text).
- `%` is the one character quoting does not neutralize - cmd.exe still attempts `%VAR%`
  expansion even inside a quoted argument. Caret-escaping it while still inside quotes suppresses
  the expansion but leaves the caret itself in the delivered text (also confirmed empirically).
  The fix is to close the quote, caret-escape the `%` outside quotes (where cmd.exe actually
  consumes the caret), then reopen the quote - closing and reopening a quote in a matched pair
  never changes cmd's overall quote parity, so later text's operator-safety is unaffected.
- A literal embedded double-quote in the Prompt is rejected outright (surfaced as a row
  validation error, blocking the batch like an invalid From Branch) rather than escaped. cmd.exe's
  quote-parity tracking is a simple toggle on every literal `"` character, with no awareness of
  the CRT's own backslash-escaping convention for an embedded quote - escaping one could
  desynchronize the two, in a way that's very hard to reason about safely for an edge case
  uncommon enough in an authored prompt that rejecting it is the simpler, safer choice.
- Real newlines in a multi-line Prompt are flattened to the literal two-character sequence `\n`
  so the command line stays single-line; Claude still reads the intended line breaks as literal
  `\n` text (confirmed this reads naturally rather than needing a real newline byte).

## Risks / Trade-offs

- **A worktree row with both From Branch and To Branch left blank will fail by design.** Blank →
  blank resolves to the repository's current branch for both, which is already checked out
  somewhere; `git worktree add` refuses ("already used by worktree at ..."). This is expected git
  behavior surfaced through the existing Provisioning-failure UI, not a new failure mode to
  design around, but it's a likely first stumble for a user leaving every branch column blank on
  a repo-backed row.
- **Concurrent `git worktree add` against the same repository** (multiple rows, one repo,
  different branches) is a new-for-this-app concurrency pattern - `SessionProvisioningService`
  already supports running N jobs concurrently (keyed by session id, no shared mutex), but this
  is the first feature to actually exercise several worktree-adds against one repo at once.
- **A Prompt containing a double-quote is simply unsupported**, per the Decisions section above -
  accepted as the right trade-off over a fragile escape, but worth remembering if a future change
  wants to lift this restriction (it would need a different mechanism entirely, e.g. not routing
  the prompt through `cmd.exe` at all).

## Migration Plan

None - purely additive (new menu item, new window, new package reference, new provisioning entry
point). No existing data format, settings schema, or persisted session record changes.
