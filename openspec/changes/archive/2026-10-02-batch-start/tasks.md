# Tasks

All tasks below are already implemented, tested, and committed on `main` (commits `16ae54b`,
`3f98f8c`, `af7e3cc`, `34e1fdf`, `d28b7f0`). This file documents the work retroactively.

## 1. Template, parsing, read-only load

- [x] 1.1 Add ClosedXML package reference and verify `dotnet build` succeeds
- [x] 1.2 Implement `BatchStartTemplateWriter` (writes the 5-column header + example row) and
  verify a round-trip test (write a real file, read it back) passes
- [x] 1.3 Implement `BatchStartRowParser` (header validation, stop condition, `Unnamed N`
  auto-naming, whitespace trimming) and verify unit tests cover header validation
  (positive + each-column-wrong), the stop condition, the auto-naming counter, and trimming
- [x] 1.4 Add `BatchStartWindow` chrome (Save Template / Browse buttons, read-only preview grid)
  and wire the new "Batch Start..." menu item (Project and Session context menus) to open it

## 2. Directory resolution and validation

- [x] 2.1 Implement `BatchStartRowViewModel` as an editable, `INotifyPropertyChanged`-backed grid
  row and verify the grid is editable end to end
- [x] 2.2 Implement `BatchStartPlanningModel`'s directory-resolution half (resolved directory,
  existence, repo detection, cached by resolved directory) and verify unit tests cover
  explicit-vs-default resolution, existence detection, and missing-directory counting
- [x] 2.3 Add the default-directory picker above the grid's Directory column and the
  "Create N missing directories" checkbox, and verify both recompute live as rows/default change

## 3. Worktree and branch logic

- [x] 3.1 Add the global "Use worktrees"/"Checkout submodules"/"...recursively" toggles, seeded
  from existing `AppSettings` defaults
- [x] 3.2 Implement `BranchPickerControl` (searchable combo mirroring `AddSessionDialog`'s, "N/A"
  when not a repo) and wire it as the From/To Branch grid columns
- [x] 3.3 Extend `BatchStartPlanningModel` with effective From/To Branch resolution, local-branch
  existence checking, and From Branch validation, and verify unit tests cover blank-branch
  resolution, an invalid From Branch, the local-vs-remote To Branch distinction, and the
  aggregated multi-row error list

## 4. Starting sessions

- [x] 4.1 Implement `CommandLineArgumentEscaper.ToCmdSafeArgument`, with its algorithm verified
  against a throwaway argv-echoing helper launched through `cmd.exe /c` (not assumed from
  general cmd.exe escaping folklore), and verify unit tests cover plain text, each cmd
  metacharacter, `%` expansion suppression, an embedded double-quote being rejected, a trailing
  backslash, and newline flattening
- [x] 4.2 Add `SessionProvisioningService.StartFromRef` (existing-branch-reuse vs. new-branch
  creation), sharing a renamed `RunPipelineAsync` helper with the existing `Start`, and verify
  existing `Start`-based tests still pass unchanged
- [x] 4.3 Add `MainWindow.LaunchSession`'s optional `initialPrompt` parameter (applied only on a
  session's first-ever launch) and the `pendingAutoLaunchPrompts` auto-launch-after-provisioning
  hook, scoped so the existing single-session Add Session flow is unaffected
- [x] 4.4 Wire the "Start Sessions" button: batch-wide validation (missing directories, invalid
  From Branch references, a Prompt containing a double-quote), the >3-rows confirmation, and
  per-row session creation/launch via `MainWindow.OnBatchStart`
- [x] 4.5 Remove the unused `IGitWorktree.TryCreateFromRef`/`GitWorktreeAdapter` addition once
  wiring `StartFromRef` showed `SessionProvisioningService` never needed it, and verify the full
  test suite still passes (385 tests)

## 5. Verification

- [x] 5.1 Confirm `dotnet build` succeeds for both the app and test projects after each group
- [x] 5.2 Confirm the full unit test suite passes (385 tests: parsing, planning model, command-
  line escaping, plus all pre-existing tests unaffected)
- [x] 5.3 Launch the Debug build after each group to confirm no startup crash from the new menu
  items/window
