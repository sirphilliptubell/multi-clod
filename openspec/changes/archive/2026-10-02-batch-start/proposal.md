# Proposal

## Why

Creating several Claude Code sessions at once meant running "Add Session..." one at a time, by
hand, for each one - slow and repetitive for a user who wants to kick off many parallel sessions
(e.g. one per ticket, one per experiment). This proposal documents the "Batch Start" feature
already implemented and committed this session: it lets a user fill in an Excel sheet (session
name, optional initial prompt, optional directory, optional from/to branch) and create + launch
every row in one action, reusing the app's existing Add-Session/worktree-provisioning machinery
rather than a parallel path.

This is written after the fact to bring the already-merged work into OpenSpec, not to plan new
work.

## What Changes

- Add a `"Batch Start..."` context-menu item below `"Add Session..."`/`"Import Session..."` on
  both Project and Session tree nodes, opening a new modal window.
- Add an `.xlsx` template (5 columns: Session Name, Prompt, Directory, From Branch, To Branch -
  only Session Name required) with "Save Template" (writes an example workbook) and "Browse"
  (loads one back, validating headers exactly).
- Add row parsing: reads data rows until the first row with both Session Name and Prompt blank;
  a Prompt-only row is auto-named `Unnamed 0`, `Unnamed 1`, etc.
- Add a fully editable grid seeded from the parsed rows (fixed row set, editable cells) with:
  - Per-row directory resolution (explicit cell wins, else a default directory set via a picker
    in the grid's Directory column header) and a "Create N missing directories" checkbox for
    rows that won't become a worktree.
  - Global "Use worktrees"/"Checkout submodules"/"...recursively" toggles.
  - A reusable branch-picker control backing new From/To Branch columns, shown only when a row's
    resolved directory is a git repository and worktrees are on.
- Add batch-wide validation: a non-existent From Branch anywhere blocks the whole batch; a Prompt
  containing a literal double-quote blocks the whole batch (rather than attempting a fragile
  escape - see design.md).
- Add "Start Sessions": confirms first above 3 rows, then creates and immediately launches every
  row - plain sessions directly, worktree rows through the existing async provisioning pipeline -
  delivering each row's optional prompt as the session's initial message.
- Add `SessionProvisioningService.StartFromRef`, an additive sibling to the existing `Start` that
  can check out an *existing* local branch into a new worktree instead of always creating one,
  and an auto-launch-after-provisioning-succeeds hook scoped entirely to batch-created sessions
  (the existing single-session Add Session flow is unaffected and still never auto-launches).
- Add a new `ClosedXML` (MIT) package dependency for reading/writing the `.xlsx` template.

## Capabilities

### New Capabilities
- `batch-start`: bulk-creating and launching many Claude Code sessions from an Excel workbook,
  including the template format, parsing/validation rules, directory and worktree/branch
  resolution, and the safe command-line delivery of each row's optional initial prompt.

### Modified Capabilities
(none - `aggregate-repo-provisioning`'s existing requirements, which cover the single "Add
Session" worktree flow, are unchanged; Batch Start reuses that same provisioning mechanism but
its one behavioral extension - reusing an existing branch, and auto-launching once provisioning
succeeds - only ever applies to batch-created sessions, so it's scoped to the new `batch-start`
capability rather than altering that spec's requirements.)

## Impact

- New files: `src/MultiClod.App/BatchStart/{BatchStartParsedRow,BatchStartRowParser,
  BatchStartTemplateWriter,BatchStartRowViewModel,BatchStartPlanningModel,
  BranchPickerControl.xaml[.cs],BatchStartWindow.xaml[.cs],CommandLineArgumentEscaper,
  BatchStartSessionPlan}.cs`, plus matching tests under `tests/MultiClod.App.Tests/`.
- Modified: `MultiClod.App.csproj` (new ClosedXML package reference), `MainWindow.xaml.cs` (new
  menu items, `OnBatchStart`, `LaunchSession` gained an optional `initialPrompt` parameter,
  `OnProvisioningCompleted` gained a batch-only auto-launch hook), `Provisioning\
  SessionProvisioningService.cs` (new `StartFromRef`, shared `RunPipelineAsync` helper).
- No changes to the existing single-session "Add Session" dialog's own behavior or requirements.
