# Tasks

## 1. Settings logic

- [x] 1.1 Declare the eight top-level settings, with described defaults and custom time patterns (design decisions 3 and 4); verify with tests that absent, each known value, an unknown value and a wrong type map to the right choice, and that `%H:%M` shows as custom
- [x] 1.2 Add reading and saving of `blockWritesOutsideWorkingDirectories` through a shared method for keys inside `permissions` (design decisions 1 and 2); verify with tests that other permissions and `defaultMode` are kept, an emptied `permissions` is removed, and false reads as the default

## 2. Page

- [x] 2.1 Add the Display category and the rows for the eight top-level settings, each with an explanation; verify in the running app that each choice writes the expected value and the default removes it
- [x] 2.2 Add the row for blocking edits outside the project; verify in the running app that turning it on and off keeps the default permission mode and other permissions
- [x] 2.3 Update the Claude page description in `README.md`; verify by reading it against the finished page

## 3. Integration

- [x] 3.1 Build and run the full test suite with the commands in `CLAUDE.md`; verify that all tests pass
- [x] 3.2 Walk through the new settings in a Debug build with scratch `MULTICLOD_DATA_DIR` and `CLAUDE_CONFIG_DIR`, in every theme; verify that they are found by search, unrecognized values are kept, a broken file disables them, and the real `~/.claude/settings.json` is unchanged

## Workflow follow-up

- Implement `add-settings-categories` first, and archive `add-claude-settings` before this change.
- Archive the change once it is implemented and verified, syncing the specs.
