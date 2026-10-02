# git-library Specification

## Purpose

Defines the contract of the MultiClod.Git library: the one place MultiClod runs the git command line, with a
mockable process seam, atomic commands, composite operations, and consistent failure reporting so callers and tests
never need a real git executable.

## Requirements

### Requirement: All git execution goes through one mockable process seam
The library SHALL start the git executable only through a single runner abstraction that accepts an executable name,
an argument list, a working directory and a cancellation token, and returns the exit code, standard output and
standard error. No other code in the application SHALL start `git` directly. The runner SHALL pass arguments as a
list (not a pre-joined string) so values containing spaces or quotes are not re-parsed.

#### Scenario: Commands are testable without git installed
- **WHEN** a command or operation is exercised in a test with a substituted runner that returns canned output
- **THEN** no git process is started and the result is derived solely from the canned output

#### Scenario: Arguments with spaces are preserved
- **WHEN** a command is given a path or branch name containing spaces
- **THEN** the runner receives it as a single argument element

### Requirement: Commands are atomic and configured through optional settings
Each command SHALL perform exactly one git invocation shape, take its required inputs as parameters, and take
optional flags through an optional configuration callback that is invoked at most once per call. A command SHALL NOT
combine several git invocations or interpret their meaning beyond parsing its own output.

#### Scenario: Optional flag omitted
- **WHEN** a command is called without a configuration callback
- **THEN** only the arguments for its required inputs are passed to git

#### Scenario: Optional flag supplied
- **WHEN** a command's configuration callback sets an option such as recursive or force
- **THEN** the corresponding git flag is present in the argument list

### Requirement: Commands throw on failure
A command SHALL throw a command-failed error carrying the exit code, standard output and standard error when git
exits non-zero, and SHALL throw a distinct git-not-found error when the git executable cannot be started. A command
SHALL throw a distinct working-directory-not-found error when the supplied working directory does not exist.
Cancellation SHALL surface as operation cancellation and terminate the running git process.

#### Scenario: Non-zero exit
- **WHEN** git exits with a non-zero code for a command
- **THEN** the command throws a command-failed error exposing that exit code and stderr

#### Scenario: Git missing
- **WHEN** git is not installed or not on PATH
- **THEN** the command throws the git-not-found error rather than returning a sentinel exit code

#### Scenario: Directory removed out from under the caller
- **WHEN** the working directory no longer exists
- **THEN** the command throws the working-directory-not-found error and no unhandled platform exception escapes

#### Scenario: Cancelled while git is running
- **WHEN** the cancellation token is cancelled during a command
- **THEN** the running git process is terminated and the command ends as cancelled

### Requirement: Operations report expected outcomes as data
Operations SHALL translate the expected failures of their commands into data results instead of throwing:
a folder that is not a git repository, a repository with no `origin` remote, a missing working directory, and a
missing git executable SHALL each yield a defined not-found/false/fallback result as documented per operation.
Unexpected failures SHALL still throw. Cancellation SHALL always propagate.

#### Scenario: Folder is not a repository
- **WHEN** repository root lookup is run for a folder git does not recognize
- **THEN** the operation reports that no repository root was found and does not throw

#### Scenario: Missing origin remote
- **WHEN** the repository name is requested for a repository with no `origin` remote
- **THEN** the result is the name of the folder

#### Scenario: Cancellation is not swallowed
- **WHEN** the cancellation token is cancelled during an operation
- **THEN** the operation ends as cancelled rather than returning a data result

### Requirement: Repository inspection results match prior behavior
The repository inspection operation SHALL provide: repository root; local branches; remote branches (excluding the
symbolic remote `HEAD` entry); default remote branch (`origin/HEAD` target); current branch; whether a folder is a
linked worktree (git directory differs from git common directory, compared case-insensitively with normalized
separators); the main working tree root for a folder (the git common directory's parent, resolved to an absolute
path); the repository name (last segment of the `origin` URL without a `.git` suffix, handling SSH, scp-style and
HTTPS forms, falling back to the folder name); and the count of submodules registered directly in a folder.

#### Scenario: Repository name from SSH and HTTPS remotes
- **WHEN** `origin` is `git@host:org/repo.git` or `https://host/org/repo.git`
- **THEN** the repository name is `repo`

#### Scenario: scp-style remote without an org segment
- **WHEN** `origin` is `git@host:repo.git`
- **THEN** the repository name is `repo`

#### Scenario: Linked worktree detected
- **WHEN** the git directory and git common directory of a folder differ
- **THEN** the folder is reported as a linked worktree

#### Scenario: Main repository root from a linked worktree
- **WHEN** the main root is requested from inside a linked worktree
- **THEN** the root of the main working tree is returned, not the worktree's own folder

#### Scenario: Remote HEAD alias excluded
- **WHEN** remote branches are listed and `origin/HEAD` is present
- **THEN** it is not included in the result

### Requirement: Working-tree status walks submodules with progress and cancellation
The working-tree status operation SHALL report, for a folder: whether it has pending changes, whether it has pending
changes ignoring submodule pointer changes, whether its HEAD commit is not reachable from any remote-tracking branch,
and the relative paths of every initialized submodule (recursively) that has pending changes or unpushed commits.
Uninitialized submodules SHALL be skipped. It SHALL report progress once per submodule walked with the submodule's
relative path, its one-based index and the total count (known from the first report), and SHALL stop between
submodules when cancelled.

#### Scenario: Dirty submodule
- **WHEN** an initialized submodule has uncommitted changes
- **THEN** its relative path is in the dirty submodule list

#### Scenario: Pointer-only change
- **WHEN** only submodule pointers differ from the index
- **THEN** the folder is dirty but not dirty-ignoring-submodule-references

#### Scenario: Detached submodule HEAD unpushed
- **WHEN** a submodule's checked-out commit is on no remote-tracking branch
- **THEN** its path is in the unpushed submodule list even though it has no upstream

#### Scenario: Progress totals
- **WHEN** three initialized and one uninitialized submodule exist
- **THEN** every progress report has a total of three

### Requirement: Worktree management preserves path and failure conventions
The worktree operation SHALL compute a worktree path deterministically before any git command runs: a sibling
`<repoRoot>.worktrees\<name>` folder by default, or `<root>\<repositoryName>.<name>` when a central worktree root is
configured. Creating a worktree SHALL create the parent folder if needed, add the worktree on a new branch of the
given name based on a given base branch (or check out an existing branch when requested), and on failure return git's
own error text (or a generic message when git printed none) with no path. Removing a worktree SHALL be forced.
Checking out submodules SHALL run `submodule update --init`, recursively when requested.

#### Scenario: Sibling path
- **WHEN** repo root `C:\git\multi-clod` and name `fix-login` are given with no central root
- **THEN** the path is `C:\git\multi-clod.worktrees\fix-login`

#### Scenario: Central root path
- **WHEN** a central root `C:\wt` and repository name `multi-clod` are given for name `fix-login`
- **THEN** the path is `C:\wt\multi-clod.fix-login`

#### Scenario: Branch already exists
- **WHEN** worktree creation fails because git reports the branch exists
- **THEN** the result is a failure carrying git's message verbatim and an empty path

#### Scenario: Parent folder cannot be created
- **WHEN** the worktree's parent folder cannot be created
- **THEN** the result is a failure whose message names the folder and the cause

### Requirement: Long-running commands stream output line by line
Commands that can run long (`worktree add`, `submodule update`) SHALL accept an optional per-line output callback
that receives standard output and standard error lines, in the order produced, as they are produced rather than after
the process exits. A command given no callback SHALL still capture output for failure reporting.

#### Scenario: Live output
- **WHEN** a callback is supplied and git writes lines over time
- **THEN** the callback receives each line while git is still running

#### Scenario: Failure still carries output
- **WHEN** a streaming command fails
- **THEN** the thrown error contains the exit code and the collected standard error

### Requirement: TortoiseGit install detection and diff launch
The library SHALL report whether TortoiseGit is installed by reading the install path TortoiseGit records in the
64-bit machine registry view, treating an absent key, an empty value, or an unreadable key (I/O, access or security
failure) as "not installed" without throwing. It SHALL open the TortoiseGit diff viewer for a given path (a repository
root, submodule folder or file) by launching the recorded executable through the shell without waiting for it to
exit, passing the path quoted. When TortoiseGit is not installed, opening the diff SHALL do nothing and SHALL NOT
throw. Both operations SHALL be asynchronous and accept a cancellation token; the diff command SHALL accept optional
settings through the same optional configuration callback as other commands.

#### Scenario: Installed
- **WHEN** the registry records a non-empty TortoiseGit executable path
- **THEN** the library reports TortoiseGit as installed

#### Scenario: Not installed or unreadable
- **WHEN** the registry key is absent, the value is empty, or reading it fails with an I/O, access or security error
- **THEN** the library reports TortoiseGit as not installed and does not throw

#### Scenario: Diff launched without waiting
- **WHEN** a diff is requested for a path and TortoiseGit is installed
- **THEN** the recorded executable is started with the diff command and the quoted path, and the call returns without waiting for the viewer to close

#### Scenario: Diff requested but not installed
- **WHEN** a diff is requested and TortoiseGit is not installed
- **THEN** nothing is launched and no error is raised

### Requirement: Library registration is explicit and has no host-specific dependencies
The library SHALL expose one registration extension that adds the runner, every command and every operation
(including the TortoiseGit locator and diff command) to a standard dependency-injection service collection, SHALL be
idempotent, and SHALL depend only on CliWrap and Microsoft extension abstractions.

#### Scenario: Registration resolves everything
- **WHEN** the extension is applied to an empty service collection and a provider is built
- **THEN** every public command and operation interface resolves

#### Scenario: Applied twice
- **WHEN** the extension is applied twice
- **THEN** each service is registered once
