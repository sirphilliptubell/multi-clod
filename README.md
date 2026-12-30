# Multi-Clod

A Windows desktop app that hosts several [Claude Code](https://code.claude.com/docs) CLI sessions
in one window, organised as a tree of projects and sessions, with tooling around them: transcript
and cost views, session search, and editors for your `CLAUDE.md`, skills and output styles.

Right-click a folder (or the empty background inside one) in Windows Explorer and choose
**Multi-Clod from here** to start a session in that folder:

![Right-clicking a folder in Explorer, opening Multi-Clod, and starting a couple of sessions](docs/videos/MultiClod-Starting.gif)

## Contents

- [Install](#install)
- [Features](#features)
- [Settings](#settings)
- [Sharing a session via multi-clod:// deeplinks](#sharing-a-session-via-multi-clod-deeplinks)
- [Data and privacy](#data-and-privacy)
- [Building from source](#building-from-source)
- [Contributing and license](#contributing-and-license)
- [Publishing a release](#publishing-a-release)

## Install

1. Install the [Claude Code CLI](https://code.claude.com/docs) and make sure `claude` runs from a
   normal command prompt. Multi-Clod launches `claude` from your `PATH`; it does not bundle it.
2. Download `MultiClod.App-win-Setup.exe` from the
   [latest release](https://github.com/sirphilliptubell/multi-clod/releases/latest) and run it.

Requirements:

- Windows, x64 only.
- The .NET 8 Desktop Runtime (x64). The release is framework-dependent and declares the runtime as
  a prerequisite of the installer.

The app updates itself.

## Features

### Sessions: a project tree with embedded terminals

The Sessions panel holds a tree of projects and sessions. Each session is a real `claude` process
running in an embedded terminal in its own tab, started in the folder you chose and optionally in a
new git worktree. Sessions are remembered across restarts.

- Right-click the tree to add a project, add or import a session, rename, stop or delete, open the
  session's folder in Explorer, or open its log. Drag nodes to rearrange them; rename, move and
  delete can be undone with Ctrl+Z (redo with Ctrl+Y).
- Each session shows an activity indicator, with a sound cue when it finishes or needs your input
  while you are looking elsewhere.
- Below the tree, a sub-panel shows the selected session's own repo-local memories, context and
  skills, and output styles. It starts collapsed to a strip of icons - click one to open it, and
  drag the bar above it to resize. Each icon is greyed out when that repo has none.
- The **Multi-Clod from here** entry in Explorer's context menu (shown above) registers itself
  under `HKCU` the first time the app runs.

### Session log and costs

**View Session Log** opens a session's transcript in a separate window, including the transcripts
of the subagents it spawned. **View Session Costs** opens the same window on its cost view.

Estimated cost (Claude API prices applied to the token usage recorded in the transcripts) is shown
as a badge next to each session name, in the Session Log window, and per transcript entry. If you
are on a Claude subscription, an optional strip across the top of the window shows the estimated
cost since your billing period's start day, in total and per model family (Opus, Sonnet, ...). The
strip only counts sessions in this app.

### Import Session search

Right-click a project or session, choose **Import Session**, and search your existing Claude Code
transcripts under `~/.claude/projects` to bring a past conversation into the tree.

![Right-clicking the tree, choosing Import Session, and searching past transcripts](docs/videos/ImportingASession.gif)

Search syntax:

| You type                  | What matches                                                                                                                                                             |
| ------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `cat hat`                 | Transcripts that contain both `cat` and `hat`, anywhere and in any order.                                                                                                |
| `"the cat "`              | Transcripts that contain that exact phrase. Everything between the quotes is kept as typed, including leading and trailing spaces, so `"cat "` does not match `catalog`. |
| `"the cat " "in the" hat` | Words and phrases can be mixed. Every term must appear.                                                                                                                  |

- Matching is case-insensitive, and plain words match as substrings (`cat` matches `catalog`).
- Subagent transcripts are searched too; a match there imports the parent session.
- When the query contains a quoted phrase, a row of chips under the search box shows how it was
  split into terms.

### Context / Skills

The Context / Skills panel shows your user-level `CLAUDE.md` (honouring `CLAUDE_CONFIG_DIR`) with
the tree of files it pulls in through `@import`, recursively. Files that do not exist yet, and
imports that would form a cycle, are greyed out. Below the tree are your personal skills
(`~/.claude/skills`) and output styles (`~/.claude/output-styles`).

- Selecting a `CLAUDE.md` or imported file opens it in a markdown editor that switches between a
  rendered view and raw text.
- Selecting a skill or output style opens a structured editor: controls for the frontmatter fields
  on the left, the full frontmatter YAML and markdown body on the right.
- Right-click the Skills or Output Styles heading to add a new one or refresh the list.

### CLAUDE.md backups

While the app is running it keeps a history of your user-level `CLAUDE.md` and every file in its
`@import` tree, so a truncated or overwritten file can be recovered.

- A copy is taken at startup and whenever a file's content changes, whichever program changed it.
- Content identical to the newest backup of that file is not saved again.
- Backups are never deleted or overwritten by the app.
- They live under `~/.multi-clod/backups/claude.md/`. The top-level file is saved as
  `claude.<timestamp>.md` (UTC, `yyyyMMddTHHmmssZ`); each imported file gets its own subfolder
  under `imports/`.
- On by default; it can be turned off in Settings.

## Settings

The gear icon in the rail opens two pages of settings, listed in the panel beside it.
Each page has its own categories: select one to see its settings, or type in the search box above
them (Ctrl+F) to find settings on that page by name, explanation or option. On the Claude page you
can also search for a setting's name in the file, such as `cleanupPeriodDays`. Escape clears the
search.

### Multi-Clod page

These apply only to Multi-Clod, and persist to `~/.multi-clod/settings.json`.

- **Appearance**:
  - **Theme**: Dark, Dark (Low Contrast) or Light.
- **Sessions**:
  - **Default root folder**: the folder the Add Session form starts in.
  - **Default permission mode**: the `--permission-mode` a brand-new session starts in (Manual, Auto,
    Accept edits, Plan, or Bypass permissions). The default is "Use Claude's global setting", which
    passes no flag, so Claude Code starts in the mode set on the Claude page or its own built-in
    default. It does not change sessions that have already been started.
- **Costs**:
  - **Show estimated costs**: the cost badges described above. On by default.
  - **Show costs since subscription start**: the period strip, plus the day of the month (1-31) your
    period starts on. Off by default, and needs "Show estimated costs" on.
- **Worktrees**:
  - **Start new sessions with a git worktree** pre-checks that option in the Add Session form.
  - **Worktrees parent folder** puts new worktrees at `<folder>\<repo-name>.<worktree-name>`. Left
    empty, they go in a `<repo>.worktrees` folder next to each repo.
  - **Delete worktrees when sessions are deleted**, **Require clean worktrees before deletion** and
    **Automatically delete clean worktrees without confirming** control what happens to a session's
    worktree when the session is deleted. All three are on by default: a clean worktree is removed
    with its session, and one with uncommitted changes is not removed unless you override that for
    the session.
- **Terminal**:
  - **Use Shift+Enter for newlines**: Shift+Enter inserts a newline in a session, instead of
    Ctrl+Enter.
  - **Disable Mouse Copy**: stops Claude Code auto-copying a mouse selection to the clipboard. It
    also disables scrolling and other mouse interaction inside the CLI. Off by default; applies to
    sessions launched afterwards.
  - **Ctrl+Z triggers undo**: sends Claude Code's own undo shortcut (Ctrl+_) when you press Ctrl+Z in
    a session. On by default.
- **Backups**:
  - **Back up user CLAUDE.md**: the backups described above. On by default.
- **Deeplinks**:
  - **Trusted servers**: servers whose [deeplinks](#sharing-a-session-via-multi-clod-deeplinks) open
    without asking first, such as `https://logs.example.com`, `http://intranet:8080` or
    `\\fileserver`. Empty by default. The type, host and port must all match, so subdomains and other
    ports need their own entry.

### Claude page

These apply everywhere you run Claude Code, not just in Multi-Clod. They are saved in Claude's own
user-level settings file, `~/.claude/settings.json` (or under `CLAUDE_CONFIG_DIR` if you set it). A
project's own settings, managed settings or environment variables can take precedence.

- **Model and responses**:
  - **Default model** (`model`): Opus, Sonnet, Haiku, Fable, Opus for planning with Sonnet for
    execution, or a custom model name.
  - **Response language** (`language`): any language name.
  - **Output style** (`outputStyle`): one of Claude's built-in styles or your personal ones.
  - **Show thinking summaries** (`showThinkingSummaries`).
  - **Workflow size** (`workflowSizeGuideline`): how many agents Claude aims for in a workflow. A
    guideline, not a limit.
- **Display**:
  - **Transcript view** (`viewMode`): the view sessions start in: default, verbose or focus.
  - **Time format** (`timeFormat`): 12-hour, 24-hour or 24-hour UTC.
  - **Prompt suggestions** (`promptSuggestionEnabled`) and **Tips while Claude works**
    (`spinnerTipsEnabled`).
- **Permissions**:
  - **Default permission mode** (`permissions.defaultMode`): the mode new Claude sessions start in.
  - **Block edits outside the project** (`permissions.blockWritesOutsideWorkingDirectories`): applies
    to Claude's file editing tools in every permission mode, but not to shell commands. It also stops
    Claude from creating or leaving worktrees itself; worktrees made by Multi-Clod still work.
- **Memory and context**: **Auto memory** (`autoMemoryEnabled`), **Auto-compact**
  (`autoCompactEnabled`), **File checkpoints** (`fileCheckpointingEnabled`), which `/rewind`
  needs, and **Offer to clear context after planning** (`showClearContextOnPlanAccept`).
- **Git** (`attribution`): whether Claude is credited in commits and in pull requests, and whether
  cloud and Remote Control sessions add a link to the session.
- **While you're away**: **Continue after a usage limit resets** (`autoContinueAtUsageLimit`), how
  long Claude waits on **Unanswered questions** (`askUserQuestionTimeout`), **Session recap**
  (`awaySummaryEnabled`), and **Remote Control at startup** (`remoteControlAtStartup`).
- **Session history**:
  - **Keep session history for** (`cleanupPeriodDays`): how many days Claude keeps session transcripts
    before permanently deleting them. Pick 30, 60, 90, 180 or 365 days, enter a custom number, or
    leave it at Claude's default (30 days). Shortening it asks for confirmation first.
- **Updates**:
  - **Update channel** (`autoUpdatesChannel`): latest or stable.

Every setting has a default choice, which removes it from the file. Values the page doesn't
recognize are shown and left alone until you pick something else.

Saving changes only the setting you edited. If the file isn't valid JSON, the page says so and
leaves it alone.

## Sharing a session via multi-clod:// deeplinks

Clicking a `multi-clod://open-session-log?url=<source>` link launches (or activates an already
running copy of) the app and imports a shared Claude Code session transcript. `<source>` (URL
percent-encoded) can be an `http://`/`https://` URL, a UNC path, or a local file path pointing at a
zip.

Before contacting a server or reading a file, the app shows where the link points and asks whether
you trust it. Tick **Always trust this server** to skip the question for that server from then on, or
manage the list under Trusted servers on the [Multi-Clod page](#multi-clod-page) of Settings. A
download that redirects to a different server asks about that one too, and links to local files always
ask.

> [!WARNING]
> Any web page can present a `multi-clod://` link, so only open links from sources you trust. Opening
> a network path (`\\server\share`) can make Windows send your sign-in details to that server.

The zip should contain one or more top-level `<sessionId>.jsonl` transcripts, each with an optional
`<sessionId>/subagents/*.jsonl` folder alongside it. Anything else in the zip - other `.json`,
`.jsonl`, `.txt`, `.log`, `.md`, or unrecognized files - shows up in a separate "Other files" tab in
the viewer instead.

The import opens read-only in its own window, entirely separate from the app's own session tree and
`~/.claude/projects` data - nothing gets written there. Extracted files live under
`~/.multi-clod/deeplink-imports/` and are cleared on the next app launch.

The `multi-clod://` protocol registers itself (`HKCU\Software\Classes\multi-clod`) automatically the
first time the app runs. Debug builds register `multi-clod-debug://` instead, and each build only
accepts its own.

## Data and privacy

Where things live:

| Location                       | What                                                                                                                                                                          |
| ------------------------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `~/.multi-clod`                | The app's own data: the session tree (`sessions.json`), `settings.json`, window layout, `CLAUDE.md` backups, deeplink imports, the Explorer menu helper, and diagnostic logs. |
| `~/.multi-clod-debug`          | The same, for Debug builds, so a Debug build never shares data with an installed copy.                                                                                        |
| `~/.claude`                    | Claude Code's own data. Multi-Clod reads transcripts under `projects/`, and reads and edits your `CLAUDE.md`, skills, output styles and `settings.json` when you use those editors or the Claude settings page. |
| `%LOCALAPPDATA%\MultiClod.App` | The installed program.                                                                                                                                                        |
| `HKCU` registry                | The Explorer context-menu entry and the `multi-clod://` protocol handler.                                                                                                     |

What the app does with it:

- Transcripts, costs and search results are all computed locally, by reading Claude Code's own log
  files on your machine. Multi-Clod has no telemetry and no accounts, and does not upload your
  sessions or settings anywhere.
- It writes a small cost cache file (`<name>.mc.json`) next to each transcript it has priced under
  `~/.claude/projects`. It does not modify the transcripts themselves.
- Sessions it launches are passed an extra Claude Code settings file with hooks that report
  activity back to the app (this drives the activity indicators). Those hooks are not added to your
  own `~/.claude/settings.json`, and sessions started outside Multi-Clod never see them.
- It changes `~/.claude/settings.json` only when you change a setting on the
  [Claude page](#claude-page) of Settings.
- Each embedded session is the ordinary `claude` CLI and talks to Anthropic exactly as it would in
  any other terminal.

Network requests made by Multi-Clod itself:

- **Update checks** against this repo's GitHub Releases (installed builds only).
- **Deeplink downloads**: opening a `multi-clod://` link with an `http(s)` source downloads that
  URL, once you confirm it or if you already trust its server. See the warning [above](#sharing-a-session-via-multi-clod-deeplinks).
- A markdown file that references a remote image may cause that image to be fetched when the file
  is rendered.

## Building from source

Requirements: Windows x64 and the .NET SDK, version 8 or later (CI builds with 8.0.x). Everything
targets `net8.0-windows` and x64 only, because the vendored Windows Terminal control is an x64
native DLL.

Build and run a Debug build:

```powershell
dotnet build src\MultiClod.App\MultiClod.App.csproj -c Debug
src\MultiClod.App\bin\x64\Debug\net8.0-windows\MultiClod.App.exe
```

Run the tests. `dotnet test` does not work with this test project; build it and run the test
executable directly, which is also what the release workflow does:

```powershell
dotnet build tests\MultiClod.App.Tests\MultiClod.App.Tests.csproj -c Debug
tests\MultiClod.App.Tests\bin\x64\Debug\net8.0-windows\MultiClod.App.Tests.exe
```

Debug builds are kept apart from an installed copy: their window title ends in "(Debug)", they use
`~/.multi-clod-debug`, they have their own single-instance lock, and they never check for updates.

### Throwaway instances

Set `MULTICLOD_DATA_DIR` to point one launch at a scratch data directory. That instance gets its own
`sessions.json`, settings, hooks file and logs, and touches none of your real app data. Set
`CLAUDE_CONFIG_DIR` as well if you will change anything on the Claude settings page, which otherwise
edits your real `~/.claude/settings.json`:

```powershell
$env:MULTICLOD_DATA_DIR = "$env:TEMP\multi-clod-scratch"
$env:CLAUDE_CONFIG_DIR = "$env:TEMP\multi-clod-scratch\claude"  # optional; also needs a fresh Claude login
Start-Process src\MultiClod.App\bin\x64\Debug\net8.0-windows\MultiClod.App.exe
```

- Launch it detached (`Start-Process`), not as a backgrounded shell job. Without a real console the
  embedded `claude` exits immediately and the terminal pane stays empty.
- Close any Debug instance that is already running first. A second launch hands off to the first
  one, which still has the first one's `MULTICLOD_DATA_DIR`.
- Debug and Release builds share the process name `MultiClod.App`. When stopping one from a script,
  filter by path (for example `*bin\x64\Debug*`), not by name.

## Contributing and license

Issues and pull requests are welcome at
[sirphilliptubell/multi-clod](https://github.com/sirphilliptubell/multi-clod). Please run the tests
before opening a pull request. Behaviour contracts for some features live under
[`openspec/specs`](openspec/specs), and [`LEXICON.md`](LEXICON.md) defines the vocabulary used for
Claude Code's on-disk session layout.

Multi-Clod is released under the [MIT License](LICENSE).

## Publishing a release

For maintainers. Releases are built and published automatically by
[`.github/workflows/release.yml`](.github/workflows/release.yml). Pushing a `vX.Y.Z` tag to `main`
triggers the workflow, which runs the tests, publishes the app, packs it with `vpk`, and uploads the
packages to a GitHub Release on this repo - the running app checks that same repo (via Velopack's
`GithubSource`) for updates. If a test fails, nothing is published.

No version number is stored in any project file: the `vX.Y.Z` git tags are the single source of
truth, and the workflow derives the package version from the tag that triggered it.
