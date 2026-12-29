# Tasks

## 1. Claude settings file access

- [x] 1.1 Add `ClaudeSettings/ClaudeUserSettingsStore.cs` with loading (design decision 1); verify with tests for a missing file, absent keys, set values, syntax error, empty file, non-object root, non-object `permissions` and duplicate keys
- [x] 1.2 Add saving and removing a single key; verify with tests that unknown keys, order and non-ASCII text survive, that a change made to the file after loading is kept, that an empty `permissions` is removed, and that removing from a missing file creates nothing
- [x] 1.3 Make writes atomic, link-preserving and error-reporting (design decision 2); verify with tests that a read-only or unusable file is left byte-for-byte unchanged with an error returned and no temporary file left behind, and that a symbolic link survives (skip where links can't be created); the link test was skipped on the development machine, which does not permit creating links

## 2. Setting logic

- [x] 2.1 Add the retention type: choice mapping, custom input validation and the shortening check (design decision 3); verify with tests for absent, 30, 45, 0, fraction, text, 36500 and 36501, and for shortening from 365 to 60, 365 to Default, absent to 30, and invalid to 365
- [x] 2.2 Add the global permission mode mapping (design decision 9); verify with tests that every documented value maps both ways, `manual` reads as Manual, Manual writes `default`, and an unknown value is retained

## 3. Settings pages

- [x] 3.1 Create the two page icons as shared XAML resources; verify by viewing them at their list size in all three themes
- [x] 3.2 Add the `SettingsPanel` page list and page switching to `MainWindow`; verify in the running app that Multi-Clod is selected first, the selection survives leaving and returning, and other sections' panels are unaffected
- [x] 3.3 Retitle `SettingsView` to Multi-Clod with its scope text; verify that all existing settings are present with their saved values

## 4. Claude page

- [x] 4.1 Add `ClaudeSettingsView` with scope text, file path, and the disabled state with its error and "Open file" button; verify in the running app with a valid, missing and broken file
- [x] 4.2 Add the retention dropdown, custom field and confirmation; verify in the running app that each choice produces the expected file, invalid input is explained and not saved, and declining restores the previous selection
- [x] 4.3 Add the global permission mode dropdown and precedence text; verify in the running app that choosing a mode and returning to the built-in default update the file and keep other `permissions` entries
- [x] 4.4 Refresh on show and on window activation (design decision 7); verify that an external edit appears on return, uncommitted custom input is not discarded, and viewing the page leaves the file's modified time unchanged

## 5. Permission mode override

- [x] 5.1 Reword the first option on the Multi-Clod page to name the current global value; verify in the running app for a set, unset and unreadable global value
- [x] 5.2 Verify in the running app that a new session gets no `--permission-mode` flag with that option selected, and gets the chosen flag otherwise

## 6. Documentation and integration

- [x] 6.1 Update the Settings description in `CLAUDE.md` and `README.md`, and add to `CLAUDE.md`'s manual testing section that Debug builds edit the real Claude settings unless `CLAUDE_CONFIG_DIR` is set; verify by reading them against the finished app
- [x] 6.2 Build and run the full test suite with the commands in `CLAUDE.md`; verify that all tests pass
- [x] 6.3 Walk through the scenarios of both specs in a Debug build with scratch `MULTICLOD_DATA_DIR` and `CLAUDE_CONFIG_DIR`; verify that the real `~/.claude/settings.json` is unchanged

## Workflow follow-up

- Archive the change once it is implemented and verified, syncing the specs.
