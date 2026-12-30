# Proposal

## Why

`add-claude-settings` covered the most useful simple Claude settings. Nine more are just as simple, and users can currently change them only in `/config` or by editing JSON.

## What Changes

Add these settings to the Claude page:

- **Display** (new category)
  - Transcript view (`viewMode`)
  - Time format (`timeFormat`)
  - Prompt suggestions (`promptSuggestionEnabled`)
  - Tips while Claude works (`spinnerTipsEnabled`)
- **Model and responses**
  - Workflow size (`workflowSizeGuideline`)
- **Permissions**
  - Block edits outside the project (`permissions.blockWritesOutsideWorkingDirectories`)
- **Memory and context**
  - Offer to clear context after planning (`showClearContextOnPlanAccept`)
- **While you're away**
  - Session recap (`awaySummaryEnabled`)
  - Remote Control at startup (`remoteControlAtStartup`)

Out of scope: Claude's own theme and display renderer, worktree options, vim keys, custom time patterns, and settings stored in `~/.claude.json`.

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `claude-global-settings`: adds the settings above

## Impact

- `src/MultiClod.App/ClaudeSettings/`: more declared settings, and saving another key inside `permissions`
- `src/MultiClod.App/Settings/ClaudeSettingsView.xaml` / `.xaml.cs`: new rows and the Display category
- `tests/MultiClod.App.Tests/`: tests for the new values
- `README.md`: Claude page description
- Builds on `add-claude-settings`, and uses the categories from `add-settings-categories`
