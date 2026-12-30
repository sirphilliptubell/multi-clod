# Spec Delta

## ADDED Requirements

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
