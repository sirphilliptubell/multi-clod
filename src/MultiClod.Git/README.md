# MultiClod.Git

Typed wrappers for the `git` command line, plus a few operations built on them, and the TortoiseGit integration.
The app runs git only through this library; if something is missing it is added here rather than started by hand
with `Process.Start("git")` or `Cli.Wrap("git")`. Windows-only (`net8.0-windows`): the TortoiseGit namespace reads
the registry and shell-executes `TortoiseGitProc.exe`.

The library has three namespaces:

- **`Commands`** - one public interface per atomic git invocation shape (`IGitShowToplevel`, `IGitListLocalBranches`,
  `IGitWorktreeAdd`, `IGitSubmoduleUpdate`, ...). Required inputs are parameters; optional flags come through an
  optional `Action<Options>? configure` callback. A command throws `GitCommandFailedException` (exit code + stderr) on a
  non-zero exit, `GitNotFoundException` when git is not installed, and `GitWorkingDirectoryNotFoundException` when the
  working directory is gone. Commands that can run long (`IGitWorktreeAdd`, `IGitSubmoduleUpdate`) take an
  `OnOutputLine` option that receives stdout/stderr lines while git is still running.
- **`Operations`** - composites over commands that report expected outcomes as data instead of throwing:
  `IRepositoryInspector` ("not a repo" is `null`/empty/`false`), `IWorkingTreeStatusProvider` (recursive submodule walk
  with progress and cancellation), `IWorktreeManager` (`GitOperationResult` / `WorktreeCreateResult` carrying git's own
  error text). Cancellation always propagates.
- **`Tortoise`** - `ITortoiseGitLocator` (is TortoiseGit installed, and where) and `ITortoiseGitDiff` (open its diff
  viewer without waiting for it to close).

Everything is asynchronous and takes a `CancellationToken`; cancelling kills the running git process.

## Registration

```csharp
services.AddMultiClodGit();
```

Idempotent, explicit registrations, only Microsoft DI abstractions. The app builds a provider containing just these
services (`MultiClod.App.Git.GitServices`) and passes the resolved interfaces to its hand-wired objects.

## Tests

Every command and operation is tested without a git process by mocking `ICliRunner`, the single seam through which
the library starts a process (`CliRunner` is the only type that touches CliWrap). Commands are tested against a
mocked runner that records the exact argument lists; operations against mocked commands. Sample git output in the
tests was captured from real git. Two deliberate gaps: the registry read inside `TortoiseGitLocator`, and the
`Process.Start` inside `ShellLauncher` - both are three-line wrappers (the launcher sits behind an internal seam so
`ITortoiseGitDiff` itself is tested).

```
dotnet run --project tests/MultiClod.Git.Tests
```

(TUnit runs on Microsoft.Testing.Platform, so the test project is run as an executable rather than with
`dotnet test`.)
