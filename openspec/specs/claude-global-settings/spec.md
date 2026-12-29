# claude-global-settings Specification

## Purpose

Lets users view and change Claude Code's own user-level settings from the app, without damaging a settings file that Claude Code and other programs also edit.

## Requirements

### Requirement: User-level settings file
The Claude page SHALL read and write Claude Code's user-level `settings.json`, honoring `CLAUDE_CONFIG_DIR`. It SHALL NOT change project-level, local or managed settings files.

#### Scenario: Default location
- **WHEN** `CLAUDE_CONFIG_DIR` is not set
- **THEN** the page uses `~/.claude/settings.json`

#### Scenario: Overridden location
- **WHEN** `CLAUDE_CONFIG_DIR` is set
- **THEN** the page uses `settings.json` in that directory

#### Scenario: File does not exist
- **WHEN** the settings file does not exist
- **THEN** every setting shows as its default, and the file is created only when the user chooses a value other than the default

### Requirement: Session history retention choices
The page SHALL let the user choose how long Claude keeps session history (`cleanupPeriodDays`): "Default (30 days)", 30, 60, 90, 180 or 365 days, or a custom number of days.

#### Scenario: Never configured
- **WHEN** the setting is absent from the file
- **THEN** "Default (30 days)" is shown as selected

#### Scenario: Explicitly set to 30
- **WHEN** the file sets the value to 30
- **THEN** "30 days" is shown as selected, not "Default (30 days)"

#### Scenario: Choosing a listed period
- **WHEN** the user chooses 180 days
- **THEN** the file sets `cleanupPeriodDays` to 180

#### Scenario: Returning to the default
- **WHEN** the user chooses "Default (30 days)"
- **THEN** `cleanupPeriodDays` is removed from the file

#### Scenario: Existing value not in the list
- **WHEN** the file sets the value to 45
- **THEN** "Custom" is shown as selected with 45 in the number field

### Requirement: Custom retention period
Choosing "Custom" SHALL reveal a number field that accepts whole numbers from 1 to 36500. Nothing SHALL be saved until a valid number is committed by pressing Enter or leaving the field.

#### Scenario: Valid number
- **WHEN** the user enters 400 and presses Enter
- **THEN** the file sets `cleanupPeriodDays` to 400

#### Scenario: Invalid number
- **WHEN** the user enters 0, a negative number, a fraction, text, or a number above 36500
- **THEN** the page explains the allowed range and the file is not changed

#### Scenario: Invalid value already in the file
- **WHEN** the file's `cleanupPeriodDays` is not a whole number from 1 to 36500
- **THEN** the page shows that value as invalid and leaves it unchanged until the user chooses a valid one

### Requirement: Confirm shorter retention
Before saving a retention period shorter than the one in effect, the system SHALL warn that Claude may permanently delete older session history, including that of sessions listed in Multi-Clod, and SHALL save only if the user confirms. An absent value counts as 30 days, and an invalid value counts as longer than any valid one.

#### Scenario: Confirming
- **WHEN** the value is 365, the user chooses 60, and confirms the warning
- **THEN** the file sets `cleanupPeriodDays` to 60

#### Scenario: Declining
- **WHEN** the value is 365, the user chooses 60, and declines the warning
- **THEN** the file is not changed and 365 is shown as selected again

#### Scenario: Default is shorter
- **WHEN** the value is 365 and the user chooses "Default (30 days)"
- **THEN** the warning is shown

#### Scenario: Same or longer period
- **WHEN** the value is absent and the user chooses 30 or 90 days
- **THEN** the change is saved without a warning

### Requirement: Global default permission mode
The page SHALL let the user choose the mode new Claude sessions start in (`permissions.defaultMode`): Claude's built-in default, Manual, Auto, Accept edits, Plan, Don't ask, or Bypass permissions. It SHALL state that project or managed settings and Multi-Clod's own override can take precedence.

#### Scenario: Never configured
- **WHEN** the setting is absent from the file
- **THEN** "Claude's built-in default" is shown as selected

#### Scenario: Choosing a mode
- **WHEN** the user chooses Plan
- **THEN** the file sets `permissions.defaultMode` to `plan` and keeps all other permission settings

#### Scenario: Returning to the built-in default
- **WHEN** the user chooses "Claude's built-in default"
- **THEN** `permissions.defaultMode` is removed and all other permission settings are kept

#### Scenario: Unrecognized mode
- **WHEN** the file contains a mode the app does not recognize
- **THEN** the page shows that value as it is and leaves it unchanged until the user chooses another

### Requirement: Other settings are preserved
Saving a setting SHALL change only that setting. Every other setting in the file, including changes other programs made since the page was opened, SHALL keep its value and order.

#### Scenario: Unrelated settings
- **WHEN** the file contains hooks, plugins and settings unknown to the app, and the user changes the retention period
- **THEN** all of them have the same values and order afterwards

#### Scenario: Another program changed the file
- **WHEN** another program changes the model setting while the page is open and the user then changes the retention period
- **THEN** the file contains both changes

### Requirement: Unusable file is never overwritten
If the settings file cannot be read or is not a valid JSON object, the page SHALL say so, disable its settings and offer to open the file. It SHALL NOT write to the file while it is in that state.

#### Scenario: Syntax error
- **WHEN** the file has a JSON syntax error and the Claude page is shown
- **THEN** the page reports that the file cannot be read, its settings are disabled, and the file is unchanged

#### Scenario: File breaks while the page is open
- **WHEN** the file becomes invalid after the page was shown and the user changes a setting
- **THEN** the change is not saved, the file is unchanged, and the page reports the problem

#### Scenario: File repaired
- **WHEN** the file is repaired and the user returns to the app or the page
- **THEN** the settings are enabled again and show the current values

### Requirement: Save failures are reported
If a setting cannot be saved, the page SHALL say that it was not saved and show the value still in effect. The previous file content SHALL remain intact.

#### Scenario: File is read-only
- **WHEN** the file cannot be written and the user changes a setting
- **THEN** the page reports that the change was not saved and shows the previous value

### Requirement: Page reflects current values
The page SHALL re-read the file whenever it is shown and whenever the app window regains focus while it is shown. Displaying or refreshing the page SHALL NOT write to the file.

#### Scenario: Edited elsewhere
- **WHEN** the user changes the retention period in a text editor and returns to the app with the Claude page open
- **THEN** the page shows the new value

#### Scenario: Only looking
- **WHEN** the user opens the Claude page and changes nothing
- **THEN** the file is not modified or created
