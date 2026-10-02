# multi-clod

See `LEXICON.md` for the domain vocabulary of how a Claude Code session is laid out on disk and
watched for changes (Main Log, Subagents Directory, Subagent Transcript).

A WPF desktop app (`MultiClod.App`) with a rail/panel/canvas layout: a narrow icon rail on the far
left (each icon has a tooltip) selects between features - Sessions (a panel managing a tree of
projects/sessions, with a canvas hosting embedded Claude Code CLI sessions via a vendored Microsoft
terminal control - below the tree, a session-scoped sub-panel shows that session's own repo-local
Memories/Context+Skills/Output Styles, each behind its own icon, greyed out when empty), Context /
Skills (a panel with a `ContextTree` showing the resolved user-level `CLAUDE.md` (honoring
`CLAUDE_CONFIG_DIR`) and its recursive `@import` tree - greying out not-yet-created or
cycle-detected nodes - above two collapsible accordion groups: Skills (the existing flat list of
personal Claude Code skills from `~/.claude/skills`) and Output Styles (personal output styles from
`~/.claude/output-styles`), each group's header dimming when it has nothing to show; selecting a
tree node (a `CLAUDE.md`/`@import`) shows it in a shared `MarkdownEditorView` canvas, which renders
the markdown and can switch to a raw-text editor, while selecting a skill or output style (or
right-clicking a Skills/Output Styles heading to add a new one) opens
`Skills\SkillEditor\SkillEditorView` or `OutputStyles\OutputStyleEditor\OutputStyleEditorView`
instead - structured controls for the file's frontmatter on the left, the full frontmatter YAML
and body markdown on the right; see https://code.claude.com/docs/en/skills.md and
https://code.claude.com/docs/en/output-styles.md for the frontmatter fields/behavior those editors
are modeling), and Settings (no
tree/list panel - just a canvas of persisted toggles/fields, e.g. default root folder, git worktree
usage, Claude permission mode, and app theme), and Claude Settings (the icon just below Settings -
no tree/list panel either; a canvas, `ClaudeSettings\ClaudeSettingsView`, that edits the *user-level*
Claude Code `settings.json` (honoring `CLAUDE_CONFIG_DIR`) as a stack of sections, currently just the
`autoMode` classifier lists/toggle. That file is owned by Claude Code and holds many keys this app
doesn't know, so it's only ever changed one key path at a time through `ClaudeSettings\Json\
JsonKeyPathEditor` (re-reading the file before each edit, atomic write, refusing to write when the
file isn't plain valid JSON) - never deserialized into a typed record and rewritten; see
`openspec/specs/claude-settings-editor`). Releases are packaged
with Velopack (`vpk`) and published as GitHub Releases on this repo (via
`.github/workflows/release.yml`, triggered by pushing a `vX.Y.Z` tag); running instances auto-update
from there. The app also registers `multi-clod://` and `multiclod://` URL protocols (one registry
and one router, so every link action works on both schemes) - see `docs/url-protocols.md`.

## Git access

All git goes through `src\MultiClod.Git` (see its `README.md`): atomic `Commands` (one per git invocation shape,
`Action<Options>? configure` for optional flags, throw on failure), composite `Operations` (report expected outcomes as
data), and a `Tortoise` namespace. Don't start `git` directly from `MultiClod.App` - add a command/operation to the
library instead. The one seam to mock in tests is `ICliRunner`; App-side consumers (`WorktreeSectionModel`,
`WorktreeRemovalModel`, `BatchStartPlanningModel`, `SessionProvisioningService`, ...) take the library's Operation/
Command interfaces and get them from `MultiClod.App.Git.GitServices` (exposed as `App.GitServices`), a git-only
service provider - there is no app-wide DI container. The library is async-only, so App call sites await it; where a
UI action can overlap with an in-flight lookup (Add Session's folder change, Batch Start's row revalidation, the
session sub-panel's repo root) the code guards against stale results rather than blocking.

## Debug vs Release processes

Debug and Release builds both produce `MultiClod.App.exe`/`MultiClod.App.dll` (same assembly
identity - WPF's pack URI resolver for `ResourceDictionary.Source` merges in `App.xaml`, including
third-party ones like Markdig.Wpf's, breaks if that's ever renamed per-configuration, since
`Application.ResourceAssembly` can't be corrected from code either - it's already locked before any
of `App.Main`'s own statements run). They're distinguished by **output folder** instead:
`src\MultiClod.App\bin\x64\Debug\net8.0-windows\...` (or wherever `dotnet build`/F5 put it) vs. the
installed Release copy at `%LOCALAPPDATA%\MultiClod.App\current\MultiClod.App.exe`. A running
Debug build's window also gets a `" (Debug)"` title suffix and a visible border
(`MainWindow.xaml.cs`, `#if DEBUG`).

### Driving a throwaway instance for manual testing

Debug and Release share one data root (`~/.multi-clod`), so a Debug build launched as-is restores
and relaunches whatever sessions the Release install already has open - duplicating live `claude`
processes against them. Set **`MULTICLOD_DATA_DIR`** to point an instance at a scratch directory
instead (`MultiClodDataDirectory.Root`); it gets its own `sessions.json`, hooks file and
`debug-*.log`s, and touches nothing real. Unset, behavior is unchanged.

Two gotchas when scripting this:

- **Launch it detached** (PowerShell `Start-Process`), *not* as a backgrounded shell job. Under a
  job with no real console the embedded `claude` dies instantly with exit code 1 and an empty
  terminal pane (see `session-diagnostics.log`).
- Single-instance enforcement is per-configuration, so a *second* Debug launch hands off to the
  first one - which still has the *first* one's `MULTICLOD_DATA_DIR`. Close the previous instance
  (filtering by path, per below) before launching another, or its logs will land in the old
  directory.

**When checking for or stopping MultiClod processes, always filter by full path (or the window
title), never by bare process name** - e.g. `Get-Process | Where-Object { $_.Path -like
'*bin\x64\Debug*' }`, not `Get-Process -Name MultiClod.App` or `Stop-Process -Name MultiClod.App`.
Since both configurations share the same process name, a name-only match can hit a running Release
install (e.g. the one hosting the very Claude Code session doing the checking) at the same time as
a Debug build being tested - killing it out from under yourself.

## Deploy shortcuts

Typing `deploy feat` or `deploy fix` triggers a full release: version bump, tag, and push - the tag
push itself triggers `.github/workflows/release.yml`, which packages and publishes the GitHub
Release. `feat` bumps the minor version; `fix` bumps the patch version. No version is stored in any
project file - git tags (`vX.Y.Z`) on `main` are the single source of truth for the current
released version (see `README.md` for how the release pipeline works).

When triggered, do all of this without stopping to ask at each step - that's the point of the
shortcut - but always state the computed version bump before doing anything irreversible.

**Never run `git push` for anything other than the release tag itself as part of a deploy** (no
pushing commits, no force-push, etc.) - but the tag is the one exception: creating and pushing
`vX.Y.Z` is part of the shortcut, not left for the user to do manually.

1. Ignore git/commit state entirely - do not check whether the working tree is clean, staged,
   committed, or pushed, and do not stop to ask about it. Deploy packages and publishes whatever is
   currently on disk, regardless of commit status.
2. Find the latest release tag: `git describe --tags --abbrev=0 --match "v*"`.
3. Compute the next version:
   - `deploy feat` -> bump minor, reset patch to 0 (e.g. `v1.0.0` -> `v1.1.0`)
   - `deploy fix`  -> bump patch (e.g. `v1.0.0` -> `v1.0.1`)
4. Tell the user the old -> new version before doing anything irreversible.
5. Tag and push: `git tag vX.Y.Z` then `git push origin vX.Y.Z`. Pushing the tag is what triggers
   `.github/workflows/release.yml` - there's no local publish step anymore, so this is the
   irreversible action, not something that follows a successful build.
6. Watch the triggered workflow run to completion, e.g.:
   ```powershell
   gh run watch $(gh run list --workflow=release.yml --limit 1 --json databaseId --jq '.[0].databaseId')
   ```
7. Report success or failure back to the user, including a link to the run and, on success, the
   new GitHub Release.
