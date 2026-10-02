# Tasks

## 1. Project scaffolding

- [x] 1.1 Create `src/MultiClod.Git/MultiClod.Git.csproj` (`net8.0-windows`, no `UseWPF`, nullable, implicit usings, `CliWrap` + `Microsoft.Extensions.DependencyInjection.Abstractions` + `Microsoft.Extensions.Logging.Abstractions`, `InternalsVisibleTo MultiClod.Git.Tests`), honoring the repo's `Directory.Build.props`; verify `dotnet build src/MultiClod.Git` succeeds.
- [x] 1.2 Create `tests/MultiClod.Git.Tests/MultiClod.Git.Tests.csproj` modeled on `MultiClod.App.Tests` (`net8.0-windows` to match the library, `OutputType Exe`, `IsTestProject`, `TUnit`, `Moq`, project reference); add both projects to `multi-clod.slnx`; verify `dotnet test` (or `dotnet run` on the test project) discovers a placeholder TUnit test and passes.

## 2. Process seam (`ICliRunner`)

- [x] 2.1 Add `ICliRunner`, `CliResult`, the line-callback overload, and the exception types (`GitCommandFailedException`, `GitNotFoundException`, `GitWorkingDirectoryNotFoundException`) with XML docs; verify the project builds.
- [x] 2.2 Implement `CliRunner` over CliWrap (`WithValidation(None)`, argument list, forceful cancellation token, single locked delegate for both streams, `Win32Exception` native-error-2 check on outer and inner exception -> `GitNotFoundException`, `DirectoryNotFoundException` -> `GitWorkingDirectoryNotFoundException`); add `CliRunnerTests` that run with no git (non-existent executable name and non-existent working directory) and verify they pass and map to the right exceptions.

## 3. Commands

- [x] 3.1 Add the shared internal run-and-throw helper and the options base conventions; add tests that a non-zero `CliResult` throws `GitCommandFailedException` with the exit code and stderr, and a zero result returns stdout.
- [x] 3.2 Implement the rev-parse commands (`IGitShowToplevel`, `IGitRevParseGitDir`, `IGitRevParseCommonDir`, `IGitRevParseHead`) and `IGitSymbolicRef`; verify tests assert exact argument lists and trimmed output for each.
- [x] 3.3 Implement `IGitListLocalBranches`, `IGitListRemoteBranches` (typed form parses `%(refname)%09%(refname:short)` pairs), and `IGitBranchContains`; verify tests cover empty output, multi-line output and arguments, using sample output captured from real git.
- [x] 3.4 Implement `IGitStatusPorcelain` (`IgnoreSubmodules` option), `IGitSubmoduleStatus` (`Recursive` option; typed form parses the `-`/`+`/`U`/space prefix, sha and path), and `IGitRemoteGetUrl`; verify tests cover each prefix, uninitialized entries and option combinations.
- [x] 3.5 Implement `IGitWorktreeAdd` (`NewBranch`, `OnOutputLine`), `IGitWorktreeRemove` (`Force`) and `IGitSubmoduleUpdate` (`Recursive`, `OnOutputLine`); verify tests assert argument lists for new-branch vs existing-branch, forced removal, recursive vs non-recursive, and that the callback receives lines when supplied and output is still captured when it is not.

## 4. Operations

- [x] 4.1 Add public records `WorkingTreeStatus`, `WorktreeCheckProgress`, `GitOperationResult`; implement `IRepositoryInspector` porting `GitRepositoryAdapter` logic (remote-URL name parsing, `\.git` stripping, separator-normalized linked-worktree compare, `origin/HEAD` alias exclusion); verify tests with mocked commands cover every "Repository inspection results match prior behavior" scenario and the not-a-repo / missing-directory / git-missing data results.
- [x] 4.2 Implement `IWorkingTreeStatusProvider` (parse all `submodule status --recursive` entries first, skip uninitialized, per-submodule progress with fixed total, cancellation between submodules, unpushed via `branch -r --contains`); verify tests cover dirty, pointer-only, detached-HEAD-unpushed, progress totals and cancellation.
- [x] 4.3 Implement `IWorktreeManager` (`ComputeWorktreePath`, `CreateAsync` with parent-folder creation and `OnOutputLine`, forced `RemoveAsync`, `CheckoutSubmodulesAsync`) returning `GitOperationResult`; verify tests cover sibling and central path forms, git-text-or-generic failure messages, and parent-folder failure message.
- [x] 4.4 Add `AddMultiClodGit(this IServiceCollection)` with explicit idempotent `TryAddSingleton` registrations; verify a test builds a provider from an empty collection and resolves every public command/operation interface in the assembly (reflection-driven so a missed registration fails), and that applying it twice registers once.
- [x] 4.5 Add `MultiClod.Git.Tortoise`: `ITortoiseGitLocator` (64-bit registry view, `ProcPath`, IO/access/security failure means not installed), internal `IShellLauncher` seam with a `Process.Start`/`UseShellExecute` default, and `ITortoiseGitDiff` + `TortoiseGitDiffOptions` (async, `Action<Options>? configure`, no-op when not installed, quoted `/command:diff /path:"..."` argument); verify Moq tests assert the exact executable and argument string, no launch when not installed, and cancellation before launch.
- [x] 4.6 Register the Tortoise types in `AddMultiClodGit`; verify the reflection-driven registration test from 4.4 now also resolves them.
- [x] 4.7 Commit the library, its tests and the OpenSpec change progress; verify `dotnet test` on `MultiClod.Git.Tests` is green and `dotnet build multi-clod.slnx` still builds (App untouched at this point).

## 5. Migrate App: streaming provisioning

- [x] 5.1 Add `Microsoft.Extensions.DependencyInjection` to `MultiClod.App`, build the git-only `ServiceProvider` at startup, and expose the resolved operation instances to the hand-wired objects; verify the app starts (throwaway instance with `MULTICLOD_DATA_DIR`, per `CLAUDE.md`) with no behavior change.
- [x] 5.2 Change `SessionProvisioningService` to use `IWorktreeManager`/`IGitSubmoduleUpdate` with an `OnOutputLine` delegate that appends to the provisioning log file (keep file creation, failure state and cancellation in App); remove its use of `GitProcess.RunStreamingAsync`; verify existing provisioning tests pass and the log file still receives live lines.

## 6. Migrate App: worktree creation and removal

- [x] 6.1 Add `Moq` to `App.Tests`; port `GitWorktreeAdapter` consumers (`AddSessionDialog`, `AddSessionIntent`, `BatchStart*`, `SessionTreeController`, `WorktreeRemovalModel`) to `IWorktreeManager`, converting the call chains to async; verify `App.Tests` pass and a manual Add Session with worktree + Remove Worktree works in a throwaway instance.
- [x] 6.2 Port `WorktreeDeletionDialog` to `ITortoiseGitLocator`/`ITortoiseGitDiff` (evaluate installed state once up front, diff click async at the event boundary) and delete `TortoiseGitService`; verify Diff buttons still show only when TortoiseGit is installed and open the diff in a throwaway instance.
- [x] 6.3 Delete `GitWorktreeAdapter`, `IGitWorktree`; verify nothing references them and the solution builds.

## 7. Migrate App: inspection and status

- [x] 7.1 Port `IGitRepository` consumers (`WorktreeSectionModel`, `MainWindow`, `AppSettings`, `SessionScopedPaths`, `WorktreeCheckProgressWindow`) to `IRepositoryInspector` / `IWorkingTreeStatusProvider`; replace the three duplicated hand-rolled fakes in `App.Tests` with one shared set of stateful async fakes of those interfaces (`GitFakes.cs`; Moq stays for `SessionProvisioningService`, whose collaborators are single-call commands); verify `App.Tests` pass, including worktree-section and removal-model tests.
- [x] 7.2 Delete `GitRepositoryAdapter`, `IGitRepository`, `GitProcess` and the moved record types from `MultiClod.App/Git`; verify `Grep` finds no `"git"` process start or `GitProcess` reference left outside `MultiClod.Git` (including no `TortoiseGitService`) and the solution builds with no warnings from the change.

## 8. Docs and integration check

- [x] 8.1 Update `CLAUDE.md` (project description of the library, "all git goes through `MultiClod.Git`", how to mock `ICliRunner`) and `README.md` if it lists projects; add a short `src/MultiClod.Git/README.md` with the Commands/Operations split and registration snippet mirroring the reference's README; verify the documented registration snippet compiles as shown (it is the one App uses).
- [ ] 8.2 End-to-end check in a throwaway Debug instance (`MULTICLOD_DATA_DIR`, launched detached): add a session with a new worktree and submodules, watch the live log, delete the session with worktree removal, cancel a worktree status check mid-walk; verify behavior matches `aggregate-repo-provisioning` and the delete flow as before, then run `openspec validate add-multiclod-git-library --strict`.
