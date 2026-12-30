# Tasks

## 1. Filter logic

- [x] 1.1 Add `SettingsFilter` (design decisions 5 and 6); verify with tests for no search, one and several words, case and extra spaces, category name matches, dependencies up to three levels, narrowing to a category, a selected category dropping out of the results, and no matches

## 2. Shared layout

- [x] 2.1 Add `SettingItem`, `SettingsCategory` and `SettingsPageLayout` with their templates (design decisions 1, 2 and 8); verify in the running app, once task 3.1 uses them, that selecting a category shows only its settings from the top, in every theme
- [x] 2.2 Add the search box with its clear button, Escape, "no matches" text and category headings in results; verify in the running app each scenario of "Search filters the page" and "Clearing the search"

## 3. Pages

- [x] 3.1 Move the Multi-Clod settings into categories, with keywords for their options and `DependsOn` for the dependent ones; verify in the running app that every existing setting is present once, shows its saved value, saves a change, and that dependent settings are still disabled and enabled correctly
- [x] 3.2 Move the Claude settings into categories and supply their search text (design decision 4), keeping the title, scope text, file path and error above them; verify in the running app that searching for a key, an option and a personal output style finds the right setting, and that a broken file shows its error in every category
- [x] 3.3 Commit or discard uncommitted text before a field is hidden (design decision 7); verify in the running app both scenarios of "Hiding a setting does not lose input", and that the retention confirmation still works
- [x] 3.4 Add Ctrl+F and clear the search when a page is left; verify in the running app that Ctrl+F still reaches an embedded session, and that each page remembers its category
- [x] 3.5 Update the Settings descriptions in `CLAUDE.md` and `README.md` with the new layout and groups; verify by reading them against the finished pages

## 4. Integration

- [x] 4.1 Build and run the full test suite with the commands in `CLAUDE.md`; verify that all tests pass
- [x] 4.2 Walk through both pages in a Debug build with scratch `MULTICLOD_DATA_DIR` and `CLAUDE_CONFIG_DIR`, in every theme, at the default and a narrow window size; verify that nothing is cut off, the keyboard scenarios work, and the real `~/.claude/settings.json` is unchanged

## Workflow follow-up

- Archive `add-claude-settings` before this change.
- Archive the change once it is implemented and verified, syncing the specs.
