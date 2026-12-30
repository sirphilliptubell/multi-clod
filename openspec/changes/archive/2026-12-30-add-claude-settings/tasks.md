# Tasks

## 1. Settings file access

- [x] 1.1 Add `ClaudeChoiceSetting` and the declarations for the five on/off settings, `askUserQuestionTimeout` and `autoUpdatesChannel` (design decision 1); verify with tests that absent, each known value, an unknown value and a wrong type map to the right choice
- [x] 1.2 Extend the snapshot and store to read and to set or remove any declared key plus `model`, `language` and `outputStyle`; verify with tests that saving keeps all other content and order, that removing from a missing file creates nothing, and that a value of the wrong type leaves the file usable
- [x] 1.3 Add `ClaudeAttribution` and attribution saving with normalization (design decisions 5 and 7); verify with tests for every attribution scenario in the spec, a non-object `attribution`, and duplicate keys inside it

## 2. Reusable controls

- [x] 2.1 Add the choice row control (design decision 2); verify in the running app that it shows default, known and unrecognized values, and that refreshing it does not trigger a save
- [x] 2.2 Add the text field control and make `Reload`, `Save` and `CommitPendingEdit` respect every field's uncommitted input, including retention's (design decision 3); verify in the running app that Enter and leaving the field save, switching apps keeps typed text, and retention's custom field and confirmation still work as before

## 3. Page contents

- [x] 3.1 Add the "Memory and context", "While you're away" and "Updates" groups and the thinking summaries row, each with an explanation, and extend the page's scope text about precedence; verify in the running app that each choice writes the expected value and default removes it
- [x] 3.2 Add the default model dropdown with its custom field, and the language field; verify in the running app each scenario of both requirements
- [x] 3.3 Add the output style dropdown with built-in and personal styles (design decision 6); verify in the running app that a new personal style appears on return, an unknown style is kept, and a missing styles folder causes no error
- [x] 3.4 Add the "Git" group with commit credit, pull request credit and session link; verify in the running app with no attribution, custom text, `attribution: false` and `includeCoAuthoredBy: false`
- [x] 3.5 Update the Claude page description in `CLAUDE.md` and `README.md`; verify by reading it against the finished page

## 4. Integration

- [x] 4.1 Build and run the full test suite with the commands in `CLAUDE.md`; verify that all tests pass
- [x] 4.2 Walk through the page in a Debug build with scratch `MULTICLOD_DATA_DIR` and `CLAUDE_CONFIG_DIR`, in every app theme, with a valid, missing and broken file; verify that the layout is readable, a broken file disables all the new controls, and the real `~/.claude/settings.json` is unchanged

## Workflow follow-up

- Archive the change once it is implemented and verified, syncing the specs.
