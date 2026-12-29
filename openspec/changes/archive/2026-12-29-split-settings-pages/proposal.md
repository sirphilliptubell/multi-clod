# Proposal

## Why

The Settings page is one long list that configures only Multi-Clod, yet some entries (such as the default permission mode) look like global Claude settings. There is also no way in the app to change Claude's own settings, notably `cleanupPeriodDays`, which silently deletes session transcripts after 30 days by default, including those of sessions Multi-Clod still lists.

## What Changes

- Selecting the Settings gear in the rail shows two pages in the middle panel, which is empty today:
  - **Multi-Clod**: a gear with the three-burst Multi-Clod logo. Holds every setting that exists today.
  - **Claude**: a gear with a single Claude burst. Holds user-level Claude Code settings that apply everywhere, including outside Multi-Clod.
- The Claude page launches with two settings, stored in Claude's own user-level `settings.json`:
  - **Keep session history for** (`cleanupPeriodDays`): Default (30 days), 30, 60, 90, 180, 365, or a custom number of days. Default means the key is absent.
  - **Default permission mode** (`permissions.defaultMode`): the starting mode for new Claude sessions, or Claude's built-in default.
- Shortening the retention period asks for confirmation, because Claude may then permanently delete older transcripts.
- Multi-Clod's own default permission mode stays on the Multi-Clod page as an override. Its first option is reworded to "Use Claude's global setting" and shows what that currently is.
- Saving a Claude setting changes only that setting. If the file cannot be read safely, the page says so and does not write to it.

Out of scope: other Claude settings, project-level or managed settings files, and any change to how existing Multi-Clod settings behave or are stored.

## Capabilities

### New Capabilities
- `settings-pages`: How the Settings section is divided into Multi-Clod and Claude pages, how users move between them, and how Multi-Clod's permission mode override relates to Claude's global one.
- `claude-global-settings`: Viewing and editing Claude Code's user-level settings from the app, including default/unset handling, safe writes to a file shared with other programs, and confirmation of destructive changes.

### Modified Capabilities

(none - no existing spec covers the Settings page layout; `claude-md-backups` keeps its toggle and behavior, on the Multi-Clod page)

## Impact

- `src/MultiClod.App/MainWindow.xaml` / `.xaml.cs`: settings page list in the middle panel, page switching in `SetRailSection`
- `src/MultiClod.App/Settings/`: `SettingsView` heading and permission mode wording; new Claude settings view and icons
- New reader/writer for Claude's user-level `settings.json` (honors `CLAUDE_CONFIG_DIR`)
- `tests/MultiClod.App.Tests/`: tests for the reader/writer and retention logic
- `CLAUDE.md` and `README.md`: Settings descriptions
- No new dependencies. No migration of Multi-Clod's own `settings.json`.
- The app starts writing to a file owned by Claude Code, which it has only read until now.
