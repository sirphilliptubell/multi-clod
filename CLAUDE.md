# Multi-Clod

Always write the app's name as "Multi-Clod" in docs, UI text and messages. Identifiers such as
`MultiClod.App`, `~/.multi-clod`, `multi-clod://` and the repo URL keep their own spelling.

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
are modeling), and Settings (a panel listing two pages, each shown in the canvas in the
same layout, `Settings\SettingsPageLayout`: categories beside the selected one's settings, under a
search box. A new setting goes in a `SettingItem` inside a `SettingsCategory` in the page's XAML,
which is all it takes to be searchable. The Claude page
(`Settings\ClaudeSettingsView`) edits Claude Code's own user-level `settings.json`, which applies
outside this app too, one key at a time via `ClaudeSettings\ClaudeUserSettingsStore`:
`cleanupPeriodDays`, `permissions.defaultMode`, `model`, `language`, `outputStyle`, `attribution`
and a set of on/off and fixed-choice settings declared in `ClaudeSettings\ClaudeChoiceSetting`. The
Multi-Clod page (`Settings\SettingsView`)
holds the app's own persisted toggles/fields, e.g. default root folder, git worktree usage, Claude
permission mode, a default-on backup of the user-level `CLAUDE.md` and its `@import`
tree (timestamped, deduplicated copies under `~/.multi-clod/backups/claude.md/`, taken at startup
and on every content change, never pruned), an optional subscription start day that shows period-to-date
cost by model family in a status strip across the top of the window, the servers whose deeplinks
open without a trust prompt, and app theme). Releases are packaged
with Velopack (`vpk`) and published as GitHub Releases on this repo (via
`.github/workflows/release.yml`, triggered by pushing a `vX.Y.Z` tag); running instances auto-update
from there.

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

Each build also registers its own link scheme (`Deeplink\DeeplinkProtocol.cs`): Release owns
`multi-clod://` and Debug owns `multi-clod-debug://`. Neither accepts the other's links, so test
deeplinks in a Debug build with `multi-clod-debug://open-session-log?url=<source>`.

### Driving a throwaway instance for manual testing

Debug and Release use separate data roots - `~/.multi-clod-debug` for Debug and `~/.multi-clod` for
Release (`FromHereProtocol.DataDirectoryName`) - so a Debug build never touches the Release
install's sessions, settings or logs. Set **`MULTICLOD_DATA_DIR`** to point an instance at a
different scratch directory instead (`MultiClodDataDirectory.Root`) when you want a guaranteed-fresh
one (its own `sessions.json`, hooks file and `debug-*.log`s) rather than the accumulated Debug
data. Unset, behavior is unchanged.

Neither of those isolates Claude's own files: a Debug build's Claude settings page edits the real
`~/.claude/settings.json`. Set **`CLAUDE_CONFIG_DIR`** to a scratch directory too before changing
anything on that page.

Two gotchas when scripting this:

- **Launch it detached** (PowerShell `Start-Process`), *not* as a backgrounded shell job. Under a
  job with no real console the embedded `claude` dies instantly with exit code 1 and an empty
  terminal pane (see `session-diagnostics.log`).
- Single-instance enforcement is per-configuration, so a *second* Debug launch hands off to the
  first one - which still has the *first* one's `MULTICLOD_DATA_DIR`. Close the previous instance
  (filtering by path, per below) before launching another, or its logs will land in the old
  directory.

**When checking for or stopping Multi-Clod processes, always filter by full path (or the window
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

1. **Run the tests first, before anything else** - the same two steps the release workflow runs
   (the workflow aborts, publishing nothing, if any test fails, so catching it locally avoids a
   burned tag):
   ```powershell
   dotnet build tests\MultiClod.App.Tests\MultiClod.App.Tests.csproj -c Debug
   tests\MultiClod.App.Tests\bin\x64\Debug\net8.0-windows\MultiClod.App.Tests.exe
   ```
   (`dotnet test` doesn't work here - Microsoft.Testing.Platform on the .NET 10 SDK rejects it.)
   If any test fails, stop: report the failure and do not tag or push. Fix it (or ask the user)
   first.
2. Ignore git/commit state entirely - do not check whether the working tree is clean, staged,
   committed, or pushed, and do not stop to ask about it. Deploy packages and publishes whatever is
   currently on disk, regardless of commit status.
3. Find the latest release tag: `git describe --tags --abbrev=0 --match "v*"`.
4. Compute the next version:
   - `deploy feat` -> bump minor, reset patch to 0 (e.g. `v1.0.0` -> `v1.1.0`)
   - `deploy fix`  -> bump patch (e.g. `v1.0.0` -> `v1.0.1`)
5. Tell the user the old -> new version before doing anything irreversible.
6. Tag and push: `git tag vX.Y.Z` then `git push origin vX.Y.Z`. Pushing the tag is what triggers
   `.github/workflows/release.yml` - there's no local publish step anymore, so this is the
   irreversible action, not something that follows a successful build.
7. Watch the triggered workflow run to completion, e.g.:
   ```powershell
   gh run watch $(gh run list --workflow=release.yml --limit 1 --json databaseId --jq '.[0].databaseId')
   ```
8. Report success or failure back to the user, including a link to the run and, on success, the
   new GitHub Release.
