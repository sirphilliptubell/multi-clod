# Design

## Context

See proposal.md - Why. Current state (observed):

- `src/MultiClod.App/Git/GitProcess.cs` is the only place `git` is started: a sync `Run` (CliWrap via `Task.Run` +
  `GetResult`, `Win32Exception` folded into exit `-1`) and an async `RunStreamingAsync` (writes lines to a log file).
- `GitRepositoryAdapter` (implements `IGitRepository`) and `GitWorktreeAdapter` (implements `IGitWorktree`) compose
  `GitProcess` calls and parse output: porcelain status, `submodule status`, remote URL parsing, linked-worktree
  detection, and the worktree path convention. `SessionProvisioningService` also calls `RunStreamingAsync` directly.
- `MultiClod.App` has no DI container; objects are hand-wired. `App.Tests` uses TUnit with no mocking library.
- Reference design: `library-greenshades.openspec-cli` - `Commands` (one interface per CLI shape, `Action<Options>?`
  configure, raw + `...TypedAsync` forms, throws `...FailedException`), `Operations` (data outcomes), one
  `IOpenSpecCommandRunner` over `Cli.Wrap`, `CompositionRoot` extension, TUnit + Moq tests.

## Goals / Non-Goals

**Goals:**
- Every `git` process start in the solution is inside `MultiClod.Git`.
- Every command and operation is unit-testable with a mocked `ICliRunner` (commands) or mocked commands (operations).
- No change in user-visible behavior; existing parsing rules are preserved and now covered by tests.

**Non-Goals:**
- No app-wide DI migration; no Greenshades package dependencies (public repo).
- Not moving `AggregateRepositoryPatternMatcher` or any WPF/settings type.
- Not making the library platform-neutral: it is Windows-only by design (D9).
- No integration tests against a real `git.exe` in this change (mocked unit tests only).
- No new git capabilities (clone, fetch, commit, ...); only what App uses today.

## Decisions

**D1. `ICliRunner` is a narrow seam, not a mirror of CliWrap's fluent API.**
`Task<CliResult> RunAsync(string executable, IReadOnlyList<string> args, string workingDirectory, CancellationToken ct)`
and an overload that also takes `Action<string> onOutputLine`. `CliResult(ExitCode, StdOut, StdErr)`. Rationale: a
fluent `ICliWrap` makes every Moq setup a chain of `Setup`/`Returns` and leaks CliWrap types into the public surface;
a single method is trivially mockable and matches the reference's runner. The executable is a parameter so the runner
stays generic, and git commands pass `"git"` via one internal constant. Alternative rejected: `IGitCommandRunner`
hard-wired to git - less reusable for no gain. Default `CliRunner` is the only type referencing CliWrap; it sets
`WithValidation(None)`, passes the token as CliWrap's forceful-cancellation token (so a cancelled worktree check
kills the running `git.exe`, as `GitProcess` does today), and for the streaming overload pipes both streams through
one locked delegate to preserve ordering.

**D2. Failure translation lives in the runner/commands, not call sites.**
- `CliRunner` maps `Win32Exception` with native error 2 (checked on the exception and its inner exception, since
  CliWrap re-wraps without copying `NativeErrorCode`) to `GitNotFoundException`, and a `Win32Exception` raised
  while `Directory.Exists(workingDirectory)` is false to `GitWorkingDirectoryNotFoundException` (CliWrap 3.10.2 reports a
  missing working directory as a `Win32Exception` with an inner "The directory name is invalid", not as a
  `DirectoryNotFoundException`; verified by `CliRunnerTests`). This replaces
  today's `-1` sentinel and the `Directory.Exists` guards inside the adapters, so operations stay free of file-system
  dependencies and are mockable with Moq.
- Each command throws `GitCommandFailedException(CliResult)` on non-zero exit (the reference's rule). Operations catch
  the expected subset and return data. Alternative rejected: commands return `CliResult` and never throw - callers
  would repeat the exit-code check 17 times, which is the problem `GitRepositoryAdapter` has now.

**D3. One command interface per invocation shape, namespace `MultiClod.Git.Commands`.**
Chosen over one interface per git subcommand because App's calls are narrow and an intention-revealing name makes the
mock setup read clearly. Set (each with `...Async(string workingDirectory, ..., Action<TOptions>? configure, CancellationToken ct)`;
parameters illustrative, exact signatures settled during implementation):

| Command | git | Notes / options |
|---|---|---|
| `IGitShowToplevel` | `rev-parse --show-toplevel` | trimmed path |
| `IGitRevParseGitDir` | `rev-parse --git-dir` | |
| `IGitRevParseCommonDir` | `rev-parse --git-common-dir` | |
| `IGitRevParseHead` | `rev-parse HEAD` | sha |
| `IGitListLocalBranches` | `branch --format=%(refname:short)` | |
| `IGitListRemoteBranches` | `branch -r --format=%(refname)%09%(refname:short)` | parsed to full + short ref |
| `IGitBranchContains` | `branch -r --contains <sha>` | returns branch names |
| `IGitSymbolicRef` | `symbolic-ref --short <ref>` | `origin/HEAD`, `HEAD` |
| `IGitStatusPorcelain` | `status --porcelain` | `IgnoreSubmodules` |
| `IGitSubmoduleStatus` | `submodule status` | `Recursive`; parsed entries (state, sha, path) |
| `IGitSubmoduleUpdate` | `submodule update --init` | `Recursive`, `OnOutputLine` |
| `IGitRemoteGetUrl` | `remote get-url <remote>` | |
| `IGitWorktreeAdd` | `worktree add` | `NewBranch`, `OnOutputLine` |
| `IGitWorktreeRemove` | `worktree remove` | `Force` |

Each exposes a raw form (stdout string) and, where output is structured, a `...TypedAsync` form that does the parsing
(the reference's convention), so parsing is unit-tested at the command level. Commands share a small internal base/
helper for "run, throw on failure, return result" to avoid 14 copies of the same lines. Options classes are plain
mutable classes with doc comments, as in the reference.

**D4. Operations, namespace `MultiClod.Git.Operations`.**
- `IRepositoryInspector` - `TryGetRepoRootAsync`, `GetLocalBranchesAsync`, `GetRemoteBranchesAsync`,
  `GetDefaultRemoteBranchAsync`, `GetCurrentBranchAsync`, `IsLinkedWorktreeAsync`, `GetMainRepoRootAsync`,
  `GetRepositoryNameAsync`, `GetTopLevelSubmoduleCountAsync`. Ports `GitRepositoryAdapter`'s logic (remote-URL parse,
  `\.git` stripping, separator-normalized compare) as private helpers tested through the operation.
- `IWorkingTreeStatusProvider` - `GetStatusAsync(folder, IProgress<WorktreeCheckProgress>?, ct)` returning
  `WorkingTreeStatus`. Ports the recursive submodule walk; "total known from first report" is preserved by parsing
  all `submodule status --recursive` entries first.
- `IWorktreeManager` - `ComputeWorktreePath(...)` (pure, sync, public because provisioning needs the path before
  git runs), `CreateAsync` (creates parent folder, then `IGitWorktreeAdd`), `RemoveAsync` (forced),
  `CheckoutSubmodulesAsync`. Create/Remove/Checkout return a small `GitOperationResult(Success, Error)` (data, not
  exceptions, matching today's `TryCreate/TryRemove` contract and `AddSessionDialog` surfacing git's own text).
  `CreateAsync` additionally takes an optional `OnOutputLine` so provisioning can stream without bypassing the
  library; its `Directory.CreateDirectory` is the one file-system touch, and its `IOException`/
  `UnauthorizedAccessException` is converted to the failure result as today.

`WorkingTreeStatus`, `WorktreeCheckProgress` and `GitOperationResult` are public records in the library.

**D5. Async-only; App converts rather than the library blocking.**
Removes the `Task.Run(...).GetResult()` workaround. The synchronous `AddSessionDialog` worktree path and the
`WorktreeSectionModel`/`WorktreeRemovalModel` callers become async (the delete flow already runs the status check off
the UI thread with a progress window). Alternative rejected: a blocking shim in the library - it would preserve the
exact deadlock-avoidance hack this change is meant to retire. Mitigation for churn in D8.

**D6. DI: library extension + a git-only provider in App.**
`AddMultiClodGit(this IServiceCollection)` registers `ICliRunner`, all commands and operations as singletons via
explicit `TryAddSingleton` lines (idempotent; no assembly scanning, so no Greenshades `ISingletonDependency`). App's
startup builds a `ServiceProvider` containing only these and a `NullLogger`/App logger, and passes the resolved
Operations into the existing hand-wired constructors. A registration test asserts every public command/operation
interface in the assembly resolves (so a forgotten registration fails CI), and App-side objects take the **Operation
interfaces**, never concrete types or the provider.

**D7. Project layout and tests.**
`src/MultiClod.Git/MultiClod.Git.csproj` targets `net8.0-windows` (matching App; the library has no WPF, i.e. no
`UseWPF`), nullable and implicit usings on, `InternalsVisibleTo MultiClod.Git.Tests`. See D9 for why it is not plain
`net8.0`. `tests/MultiClod.Git.Tests` mirrors `App.Tests`
(`OutputType Exe`, TUnit, `IsTestProject`, no VSTest packages) plus `Moq`. Tests: per command - exact argument list
(including each option combination), raw/typed output parsing from captured real git output samples stored as test
constants, failure throw; per operation - mocks of the command interfaces, covering the scenarios in
`specs/git-library/spec.md` including cancellation and progress totals; runner error mapping is tested by injecting
a seam for the CliWrap call where practical, otherwise covered by the narrow default-runner tests that need no git
(missing executable name, missing directory). `App.Tests` gains `Moq` for `SessionProvisioningService`
(single-call command collaborators); the model tests (`WorktreeSectionModel`, `WorktreeRemovalModel`,
`BatchStartPlanningModel`) instead share one set of stateful, property-configured async fakes of the Operation
interfaces, since the same hand-rolled state was duplicated across three suites and Moq setups would not simplify it.

**D8. Migration order keeps the build green.**
Create the library and its tests first (additive); then port consumers one seam at a time, deleting each old type
once its last reference is gone, in the order: provisioning/streaming -> worktree manager -> repository inspector ->
status provider. Each step builds and runs both test projects. No behavior flag is needed.

**D9. TortoiseGit lives in `MultiClod.Git.Tortoise`; the library is Windows-only.**
`TortoiseGitService` reads `HKLM\SOFTWARE\TortoiseGit` (64-bit view, `ProcPath` value) and shell-executes
`TortoiseGitProc.exe /command:diff /path:"<path>"` without waiting. It does not go through `ICliRunner`: that seam
captures output and waits for exit, and a shell-executed GUI does neither (and cannot redirect streams). Instead:
- `ITortoiseGitLocator` (`IsInstalledAsync`, `TryGetProcPathAsync`) wraps the registry read, preserving the explicit
  64-bit view and the "I/O, access or security failure means not installed" catch.
- `ITortoiseGitDiff` (command, `DiffAsync(path, Action<TortoiseGitDiffOptions>? configure, ct)`) asks the locator for
  the executable, returns without launching when absent, otherwise starts it via `UseShellExecute = true`.
- The actual `Process.Start` sits behind a small internal `IShellLauncher` seam so `ITortoiseGitDiff` is unit-tested
  with Moq (exact executable and argument string, no-op when not installed). The registry read inside the default
  locator is intentionally thin and not unit-tested; this is the one deliberate gap in "everything mockable", since
  testing it would mean writing HKLM or abstracting `Microsoft.Win32.Registry` for a three-line read.
- Options start empty (no settings today) but exist so a future flag (e.g. a different TortoiseGit command) follows
  the library convention instead of a signature change.
Retargeting to `net8.0-windows` (rather than `net8.0` with `[SupportedOSPlatform("windows")]` and extra registry/
launcher seams) was chosen for simplicity; the cost is that the library and its test project can only be built and run
on Windows, which already holds for the whole solution (App, WPF terminal control). `AddMultiClodGit` registers both
types, and `WorktreeDeletionDialog` takes the interfaces (resolved from the same git-only provider as D6) instead of
`new TortoiseGitService()`; its diff click becomes async (fire-and-forget at the event boundary, since the launch
doesn't wait for the viewer).

## Risks / Trade-offs

- **Async conversion touches ~18 App files, several are WPF event handlers** -> convert handler-by-handler with
  `async void` only at true event boundaries; keep each conversion in its own commit with `App.Tests` green; the
  delete-worktree path already uses a background check so it is the lowest-risk first.
- **Parsing regressions when moving logic** -> capture the exact current outputs (porcelain, `submodule status`
  prefixes `-`/`+`/`U`/space, scp-style URLs) into tests *before* moving the code, per D7.
- **Two-process-start behavior differences** (`DirectoryNotFoundException` vs `Win32Exception`, exit `-1` fold) ->
  D2 centralizes them in the runner and the spec makes them explicit scenarios.
- **Granularity could sprawl** (one interface per shape) -> restricted to shapes App uses today; additions are
  deliberate library work, as in the reference's "if something is missing, add it here" rule.
- **Streaming ordering** - stdout/stderr pipes are separate; interleaving is best-effort in CliWrap, same as today.
  The single locked delegate keeps lines whole.
- **A second `ServiceProvider` in App** is a deliberate stopgap; it is easy to fold into a future app-wide container
  because App code only sees interfaces.
