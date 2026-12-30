# Proposal

## Why

The Claude settings page offers only session history retention and the default permission mode. Claude Code has many other simple settings that users can currently change only by editing JSON or finding them in `/config`.

## What Changes

Add these settings to the Claude page, saved in Claude's user-level `settings.json` and grouped by topic:

- **Model and responses**
  - Default model (`model`): Claude's aliases, or a custom model name
  - Response language (`language`)
  - Output style (`outputStyle`): built-in styles and the user's personal ones
  - Show thinking summaries (`showThinkingSummaries`)
- **Memory and context**
  - Auto memory (`autoMemoryEnabled`)
  - Auto-compact (`autoCompactEnabled`)
  - File checkpoints (`fileCheckpointingEnabled`)
- **Git**
  - Credit Claude in commits (`attribution.commit`) and in pull requests (`attribution.pr`)
  - Include session link (`attribution.sessionUrl`)
- **While you're away**
  - Continue after a usage limit resets (`autoContinueAtUsageLimit`)
  - Unanswered questions (`askUserQuestionTimeout`)
- **Updates**
  - Update channel (`autoUpdatesChannel`)

Every setting has a default choice that names Claude's default where it is fixed, and that removes the setting from the file. Values the app doesn't recognize are shown and left alone.

Out of scope: editing custom attribution text, effort level (Claude ignores it in the user file for current models), display settings, settings stored in `~/.claude.json`, project or managed settings, and structured settings such as hooks, permission rules and MCP servers.

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `claude-global-settings`: adds the settings above, and lets an attribution change convert older or shorthand attribution forms in the file to the equivalent current form

## Impact

- `src/MultiClod.App/ClaudeSettings/`: store and snapshot support more keys
- `src/MultiClod.App/Settings/ClaudeSettingsView.xaml` / `.xaml.cs`: new groups and controls
- `src/MultiClod.App/OutputStyles/`: existing discovery is reused, unchanged
- `tests/MultiClod.App.Tests/`: tests for the new values
- `CLAUDE.md` and `README.md`: Settings descriptions
- No new dependencies and no data migration
