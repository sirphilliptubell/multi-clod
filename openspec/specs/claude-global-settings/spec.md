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
Saving a setting SHALL change only that setting, except that changing an attribution setting may rewrite older or shorthand attribution forms as described in "Older and shorthand attribution forms". Every other setting in the file, including changes other programs made since the page was opened, SHALL keep its value and order.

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

### Requirement: Default choice for every setting
Each setting on the page SHALL offer a default choice, shown as selected when the setting is absent from the file. Where Claude's default is a fixed value, the choice SHALL name it. Choosing it SHALL remove the setting from the file.

#### Scenario: Never configured
- **WHEN** `autoMemoryEnabled` is absent from the file
- **THEN** "Default (on)" is shown as selected

#### Scenario: Explicitly set to the default value
- **WHEN** the file sets `autoMemoryEnabled` to true
- **THEN** "On" is shown as selected, not "Default (on)"

#### Scenario: Returning to the default
- **WHEN** the file sets `autoUpdatesChannel` to `stable` and the user chooses the default
- **THEN** `autoUpdatesChannel` is removed from the file

### Requirement: Unrecognized values are kept
When the file holds a value for one of these settings that the app does not recognize, including one of the wrong type, the page SHALL show that value as it is and leave it unchanged until the user chooses another. The other settings SHALL stay usable.

#### Scenario: Unknown value
- **WHEN** the file sets `askUserQuestionTimeout` to `30m`
- **THEN** the page shows `30m` as not recognized, and the file is unchanged

#### Scenario: Wrong type
- **WHEN** the file sets `autoCompactEnabled` to the text `"yes"`
- **THEN** the page shows that value as not recognized, and the user can still change every setting

### Requirement: On/off settings
The page SHALL let the user choose default, on or off for thinking summaries (`showThinkingSummaries`, default off), auto memory (`autoMemoryEnabled`, default on), auto-compact (`autoCompactEnabled`, default on), file checkpoints (`fileCheckpointingEnabled`, default on) and continuing after a usage limit resets (`autoContinueAtUsageLimit`, default on). Each SHALL have a short explanation of its effect.

#### Scenario: Turning a setting off
- **WHEN** the user chooses "Off" for auto-compact
- **THEN** the file sets `autoCompactEnabled` to false

#### Scenario: Turning a setting on
- **WHEN** the user chooses "On" for thinking summaries
- **THEN** the file sets `showThinkingSummaries` to true

### Requirement: Default model
The page SHALL let the user choose the model new Claude sessions start with (`model`): the account's default, Opus, Sonnet, Haiku, Fable, Opus for planning with Sonnet for execution, or a custom model name. The named choices SHALL be saved as Claude's aliases, so they follow new model versions.

#### Scenario: Choosing a named model
- **WHEN** the user chooses Opus
- **THEN** the file sets `model` to `opus`

#### Scenario: Entering a custom model
- **WHEN** the user chooses "Custom", enters `claude-opus-5-6` and presses Enter
- **THEN** the file sets `model` to `claude-opus-5-6`

#### Scenario: Existing model not in the list
- **WHEN** the file sets `model` to `sonnet[1m]`
- **THEN** "Custom" is shown as selected with `sonnet[1m]` in the text field

#### Scenario: Blank custom model
- **WHEN** the user chooses "Custom", leaves the field blank and presses Enter
- **THEN** the page asks for a model name and the file is not changed

### Requirement: Response language
The page SHALL let the user enter the language Claude responds in (`language`) as free text. Surrounding spaces SHALL be ignored, and a blank entry SHALL remove the setting. The page SHALL state that Claude does not check the name.

#### Scenario: Entering a language
- **WHEN** the user enters `Spanish` and presses Enter
- **THEN** the file sets `language` to `Spanish`

#### Scenario: Clearing the language
- **WHEN** the user clears the field and leaves it
- **THEN** `language` is removed from the file

### Requirement: Output style
The page SHALL let the user choose the output style (`outputStyle`) from the default, Claude's built-in Proactive, Concise, Explanatory and Learning styles, and the user's personal output styles. It SHALL state that a style chosen within Claude is saved for that project and takes precedence there.

#### Scenario: Choosing a built-in style
- **WHEN** the user chooses Concise
- **THEN** the file sets `outputStyle` to `Concise`

#### Scenario: Choosing a personal style
- **WHEN** a personal output style is named "Diagrams first" and the user chooses it
- **THEN** the file sets `outputStyle` to `Diagrams first`

#### Scenario: Style created while the app is open
- **WHEN** the user adds a personal output style and then opens the Claude page
- **THEN** the new style is offered

#### Scenario: Style from elsewhere
- **WHEN** the file names a style that is neither built in nor personal, such as one from a plugin
- **THEN** the page shows that name as selected and leaves it unchanged

### Requirement: Attribution in commits and pull requests
The page SHALL let the user separately turn off crediting Claude in commits (`attribution.commit`) and in pull requests (`attribution.pr`). Off SHALL save empty text. Custom text already in the file SHALL be shown as custom and kept until the user chooses another option.

#### Scenario: Turning off commit credit
- **WHEN** no attribution is configured and the user turns off crediting Claude in commits
- **THEN** the file sets `attribution.commit` to empty text and pull requests still show the default

#### Scenario: Returning to the default
- **WHEN** `attribution.commit` is the only attribution setting and the user chooses its default
- **THEN** `attribution` is removed from the file

#### Scenario: Custom text
- **WHEN** the file sets `attribution.pr` to custom text and the user turns off crediting Claude in commits
- **THEN** pull requests show as custom, and that text is unchanged

### Requirement: Session link in commits and pull requests
The page SHALL let the user choose default (on), on or off for including the claude.ai session link in commits and pull requests (`attribution.sessionUrl`). It SHALL state that this applies to cloud and Remote Control sessions.

#### Scenario: Turning the link off
- **WHEN** the user chooses "Off"
- **THEN** the file sets `attribution.sessionUrl` to false and keeps the other attribution settings

### Requirement: Older and shorthand attribution forms
The page SHALL show the effect of `attribution` set to false (all attribution off) and of the deprecated `includeCoAuthoredBy` set to false (commit and pull request credit off, unless either text is set). Changing an attribution setting SHALL replace such a form with equivalent individual settings, so that only the changed one takes on a new effect.

#### Scenario: Showing the shorthand
- **WHEN** the file sets `attribution` to false
- **THEN** commit credit, pull request credit and the session link are all shown as off

#### Scenario: Changing one part of the shorthand
- **WHEN** the file sets `attribution` to false and the user restores the default commit credit
- **THEN** commit credit is on, while pull request credit and the session link stay off

#### Scenario: Changing one part of the deprecated setting
- **WHEN** the file sets `includeCoAuthoredBy` to false without attribution text, and the user restores the default commit credit
- **THEN** `includeCoAuthoredBy` is removed, commit credit is on and pull request credit stays off

#### Scenario: Changing an unrelated setting
- **WHEN** the file sets `attribution` to false and the user changes the default model
- **THEN** `attribution` is still false

### Requirement: Unanswered questions
The page SHALL let the user choose how long Claude waits for an answer to its questions before continuing (`askUserQuestionTimeout`): the default (never continue), never, 60 seconds, 5 minutes or 10 minutes.

#### Scenario: Choosing a time
- **WHEN** the user chooses 5 minutes
- **THEN** the file sets `askUserQuestionTimeout` to `5m`

### Requirement: Update channel
The page SHALL let the user choose which releases Claude Code updates to (`autoUpdatesChannel`): the default (latest), latest or stable. It SHALL explain that stable is typically about a week old and skips releases with major regressions.

#### Scenario: Choosing stable
- **WHEN** the user chooses stable
- **THEN** the file sets `autoUpdatesChannel` to `stable`

### Requirement: Text entry is committed deliberately
A text field on the page SHALL be saved only when the user presses Enter or leaves the field. Refreshing the page SHALL NOT discard text that has not been saved yet.

#### Scenario: Returning to the app while typing
- **WHEN** the user has typed part of a language, switches to another app and returns
- **THEN** the typed text is not replaced by the value in the file

#### Scenario: Leaving the page
- **WHEN** the user has typed a language and opens another page without pressing Enter
- **THEN** the language is saved

### Requirement: Display settings
The page SHALL let the user choose the view sessions start in (`viewMode`: not set, default, verbose or focus), the time format (`timeFormat`: automatic by default, 12-hour, 24-hour or 24-hour UTC), and default (on), on or off for prompt suggestions (`promptSuggestionEnabled`) and for tips while Claude works (`spinnerTipsEnabled`).

#### Scenario: Choosing a view
- **WHEN** the user chooses the focus view
- **THEN** the file sets `viewMode` to `focus`

#### Scenario: View not set
- **WHEN** `viewMode` is absent from the file
- **THEN** the page shows that Claude uses the last view chosen, not the "default" view

#### Scenario: Choosing a time format
- **WHEN** the user chooses 24-hour UTC
- **THEN** the file sets `timeFormat` to `24-hour-utc`

#### Scenario: Custom time pattern in the file
- **WHEN** the file sets `timeFormat` to `%H:%M`
- **THEN** the page shows it as a custom format and leaves it unchanged until the user chooses another

#### Scenario: Turning off tips
- **WHEN** the user turns off tips while Claude works
- **THEN** the file sets `spinnerTipsEnabled` to false

### Requirement: Workflow size
The page SHALL let the user choose how many agents Claude aims for in a workflow (`workflowSizeGuideline`): the default for their plan, small (fewer than 5), medium (fewer than 10), large (fewer than 50) or unrestricted. It SHALL state that this is a guideline and not a limit.

#### Scenario: Choosing a size
- **WHEN** the user chooses small
- **THEN** the file sets `workflowSizeGuideline` to `small`

### Requirement: Block edits outside the project
The page SHALL let the user stop Claude's file editing tools from changing files outside the project (`permissions.blockWritesOutsideWorkingDirectories`), off by default. It SHALL state that shell commands are not covered, that Claude can no longer create or leave worktrees itself, and that turning the block off again takes effect after a restart of Claude.

#### Scenario: Turning the block on
- **WHEN** the user turns the block on
- **THEN** the file sets `permissions.blockWritesOutsideWorkingDirectories` to true and keeps all other permission settings

#### Scenario: Turning the block off
- **WHEN** the block is the only permission setting and the user turns it off
- **THEN** `permissions` is removed from the file

#### Scenario: Explicitly false
- **WHEN** the file sets the value to false
- **THEN** the page shows the block as off, because Claude treats false like an absent value

### Requirement: Clear context after planning
The page SHALL let the user choose default (off), on or off for offering to clear the conversation when a plan is approved (`showClearContextOnPlanAccept`).

#### Scenario: Turning the option on
- **WHEN** the user chooses "On"
- **THEN** the file sets `showClearContextOnPlanAccept` to true

### Requirement: Session recap
The page SHALL let the user choose default (on), on or off for the one-line recap shown when they return to a session (`awaySummaryEnabled`).

#### Scenario: Turning the recap off
- **WHEN** the user chooses "Off"
- **THEN** the file sets `awaySummaryEnabled` to false

### Requirement: Remote Control at startup
The page SHALL let the user choose whether sessions connect to Remote Control when they start (`remoteControlAtStartup`): Claude's default, on or off. It SHALL state that Claude's default can depend on the user's organization, and that connected sessions appear only in the user's own Claude account.

#### Scenario: Not set
- **WHEN** the setting is absent from the file
- **THEN** the page shows Claude's default as selected, without claiming that it is on or off

#### Scenario: Turning it on
- **WHEN** the user chooses "On"
- **THEN** the file sets `remoteControlAtStartup` to true
