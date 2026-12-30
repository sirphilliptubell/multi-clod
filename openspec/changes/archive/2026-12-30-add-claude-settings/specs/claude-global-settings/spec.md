# Spec Delta

## ADDED Requirements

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

## MODIFIED Requirements

### Requirement: Other settings are preserved
Saving a setting SHALL change only that setting, except that changing an attribution setting may rewrite older or shorthand attribution forms as described in "Older and shorthand attribution forms". Every other setting in the file, including changes other programs made since the page was opened, SHALL keep its value and order.

#### Scenario: Unrelated settings
- **WHEN** the file contains hooks, plugins and settings unknown to the app, and the user changes the retention period
- **THEN** all of them have the same values and order afterwards

#### Scenario: Another program changed the file
- **WHEN** another program changes the model setting while the page is open and the user then changes the retention period
- **THEN** the file contains both changes
