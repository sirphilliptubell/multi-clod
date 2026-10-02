# Proposal

## Why

Git is run from three places in `MultiClod.App` today: the static `GitProcess`, `GitRepositoryAdapter` /
`GitWorktreeAdapter`, and a second direct use of `GitProcess.RunStreamingAsync` in
`SessionProvisioningService`. `GitProcess` calls `Cli.Wrap("git")` directly, so nothing that builds git
argument lists or parses git output can be unit tested without a real `git.exe` and a real repository, and the
output-parsing logic is welded to WPF-hosted code. The surface is also synchronous (blocking via `Task.Run`),
which is a workaround for WPF handlers rather than a design.

`library-greenshades.openspec-cli` already solves the same problem for a different CLI: atomic `Commands`,
composite `Operations`, `Action<Options>` for optional flags, and a single mockable runner seam. Applying the same
shape here gives git its own tested library and leaves `MultiClod.App` to own only UI concerns.

## What Changes

- Add a `MultiClod.Git` class library (`net8.0-windows`, no WPF) with these namespaces:
  - `MultiClod.Git.Commands` - one public interface per atomic git invocation shape (e.g. show top-level,
    list local branches, `worktree add`, `submodule update`). Optional flags use `Action<Options>? configure`.
    Commands throw on non-zero exit.
  - `MultiClod.Git.Operations` - composites over commands (repository inspection, working-tree status walk,
    worktree create/remove/submodule checkout). Expected outcomes (not a repo, no origin, dirty, unpushed) are
    returned as data, not thrown.
  - `MultiClod.Git.Tortoise` - the TortoiseGit integration moved out of App (`TortoiseGitService`): detecting an
    install via the registry and opening the TortoiseGit diff viewer, in the same async Commands/Operations style
    (an install locator, plus a diff command with `Action<Options>? configure`).
- Add `ICliRunner` as the single mockable seam over CliWrap (`RunAsync(executable, args, workingDirectory, ct)`
  plus a streaming overload taking an output-line callback). Only the default `CliRunner` references CliWrap.
- Add `AddMultiClodGit(this IServiceCollection)` using `Microsoft.Extensions.DependencyInjection` abstractions only
  (no Greenshades packages - this is a public repo).
- Add a `MultiClod.Git.Tests` project (TUnit + Moq) that tests every command's argument construction and output
  parsing, and every operation's behavior, against a mocked `ICliRunner` / mocked commands.
- **BREAKING (internal)**: the library is async-only with `CancellationToken`. `MultiClod.App` call sites move to
  `await`; `IGitRepository`, `IGitWorktree`, `GitRepositoryAdapter`, `GitWorktreeAdapter` and `GitProcess` are
  deleted from `MultiClod.App`. Consumers (`WorktreeSectionModel`, `WorktreeRemovalModel`,
  `SessionProvisioningService`, dialogs, `MainWindow`) depend on the library's Operations/Commands instead.
- `MultiClod.App` builds a small `ServiceProvider` at startup solely for the git services and passes instances into
  its existing hand-wired objects (no app-wide DI migration).
- `SessionProvisioningService` keeps its provisioning log file; it passes an `OnOutputLine` delegate to the
  `worktree add` / `submodule update` commands instead of calling `GitProcess.RunStreamingAsync`.

## Capabilities

### New Capabilities
- `git-library`: the contract of the `MultiClod.Git` library - how git is invoked and mocked, how failures and
  git-not-found are reported, how commands and operations behave (including cancellation and streamed output).

### Modified Capabilities
<!-- None. User-visible behavior of worktree creation, removal, status checks and provisioning is intended to be
     unchanged; `aggregate-repo-provisioning` keeps its existing requirements. -->

## Impact

- **New projects**: `src/MultiClod.Git/MultiClod.Git.csproj`, `tests/MultiClod.Git.Tests/MultiClod.Git.Tests.csproj`;
  both added to `multi-clod.slnx`.
- **Removed from App**: everything in `src/MultiClod.App/Git/` that runs git (`GitProcess`, the two adapters, the two
  seam interfaces, `WorkingTreeStatus`, `WorktreeCheckProgress` move to the library), and `TortoiseGitService`
  (moves to `MultiClod.Git.Tortoise`).
- **Stays in App**: WPF types (`WorktreeSectionModel`, `WorktreeRemovalModel`, glyph/converter/settings classes) and
  `AggregateRepositoryPatternMatcher`. `WorktreeDeletionDialog` now takes the Tortoise locator/diff interfaces
  instead of `new TortoiseGitService()`, and its diff action becomes async.
- **Platform**: the library targets `net8.0-windows` (not plain `net8.0`) because the TortoiseGit integration reads
  the Windows registry and shell-executes `TortoiseGitProc.exe`; the test project targets the same.
- **Changed in App**: async conversion of ~18 files that reference the git seams (`MainWindow`, `AddSessionDialog`,
  `BatchStart*`, `SessionTreeController`, `SessionProvisioningService`, `SessionScopedPaths`, `AppSettings`, etc.),
  plus `App.Tests` updated to fake/mocks of the new Operations interfaces.
- **Dependencies**: `MultiClod.Git` -> `CliWrap`, `Microsoft.Extensions.DependencyInjection.Abstractions`,
  `Microsoft.Extensions.Logging.Abstractions`. `MultiClod.App` gains `Microsoft.Extensions.DependencyInjection`.
  `App.Tests` gains `Moq`.
