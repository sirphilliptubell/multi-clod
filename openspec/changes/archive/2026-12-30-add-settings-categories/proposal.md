# Proposal

## Why

Both settings pages are one long scrolling list, and the Claude page is still growing. Finding a setting means scrolling past everything else.

## What Changes

- Each settings page gets a list of categories on its left. Selecting a category shows only that category's settings on the right.
- A search box above them filters the current page to matching settings, and the category list to categories with matches.
- The "Multi-Clod" and "Claude" list stays where it is, in the middle panel. The new layout replaces only the area to its right.
- The settings are regrouped where it makes them easier to find:
  - **Multi-Clod**: Appearance, Sessions, Costs, Worktrees, Terminal, Backups, Deeplinks. Costs is split from Sessions, and the single "General" setting (Shift+Enter) moves to Terminal.
  - **Claude**: Model and responses, Permissions, Memory and context, Git, While you're away, Session history, Updates.

Out of scope: new settings (see `add-more-claude-settings`), searching both pages at once, nested categories, and any change to what a setting does or how it is stored.

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `settings-pages`: adds categories and search within each page

## Impact

- `src/MultiClod.App/Settings/`: a shared layout for both pages, WPF-free filter logic, and regrouped XAML in `SettingsView` and `ClaudeSettingsView`
- `src/MultiClod.App/MainWindow.xaml.cs`: Ctrl+F, and clearing the search when a page is left
- `tests/MultiClod.App.Tests/`: tests for the filter logic
- `CLAUDE.md` and `README.md`: Settings descriptions
- No new dependencies and no data migration
