# settings-pages Specification

## Purpose

Defines how the Settings section separates preferences that affect only Multi-Clod from Claude Code settings that apply everywhere, so users can tell what a change will affect.

## Requirements

### Requirement: Two settings pages
While the Settings section is active, the middle panel SHALL list two pages, "Multi-Clod" and "Claude", in that order. Selecting a page SHALL show its settings in the canvas and mark it as selected.

#### Scenario: Opening Settings for the first time after launch
- **WHEN** the user selects the Settings gear for the first time since the app started
- **THEN** both pages are listed and the Multi-Clod page is selected and shown

#### Scenario: Switching pages
- **WHEN** the user selects the Claude page
- **THEN** the canvas shows the Claude settings and only the Claude page is marked as selected

#### Scenario: Returning to Settings
- **WHEN** the user selects the Claude page, moves to another section, and returns to Settings while the app is still running
- **THEN** the Claude page is still selected and shown

#### Scenario: Leaving Settings
- **WHEN** the user moves from Settings to another section
- **THEN** the page list and settings are hidden and that section's own panel is shown

### Requirement: Distinct page icons
Each page SHALL have its own icon: a gear with the three-burst Multi-Clod logo for Multi-Clod, and a gear with a single Claude burst for Claude. The Settings icon in the rail SHALL remain a plain gear.

#### Scenario: Telling the pages apart
- **WHEN** the page list is shown in any app theme
- **THEN** the two icons are legible and distinguishable from each other, each next to its page name

### Requirement: Page scope is stated
Each page SHALL state at the top what its settings affect. The Claude page SHALL also show the path of the file it edits.

#### Scenario: Multi-Clod page
- **WHEN** the Multi-Clod page is shown
- **THEN** it says its settings apply only to Multi-Clod

#### Scenario: Claude page
- **WHEN** the Claude page is shown
- **THEN** it says its settings apply everywhere the user runs Claude Code and shows the full path of the settings file

### Requirement: Existing settings stay on the Multi-Clod page
Every setting available before this change SHALL be on the Multi-Clod page, with its saved value and behavior unchanged.

#### Scenario: Upgrading
- **WHEN** a user with saved settings updates to a version with two pages
- **THEN** the Multi-Clod page shows all of their previous choices

### Requirement: Permission mode override
The Multi-Clod page's default permission mode SHALL apply only to new sessions started from Multi-Clod. Its first option SHALL be "Use Claude's global setting", naming the current global value, and SHALL leave the choice of mode to Claude.

#### Scenario: Following the global setting
- **WHEN** "Use Claude's global setting" is selected and the user starts a new session
- **THEN** Multi-Clod does not specify a permission mode for that session

#### Scenario: Overriding the global setting
- **WHEN** the global mode is Auto, the Multi-Clod mode is Plan, and the user starts a new session in Multi-Clod
- **THEN** that session starts in Plan mode and the global setting is unchanged

#### Scenario: Global value shown
- **WHEN** the global mode is changed to Plan on the Claude page and the user returns to the Multi-Clod page
- **THEN** the first option names Plan as the current global value

#### Scenario: Global value not set
- **WHEN** no global mode is set
- **THEN** the first option says that Claude's built-in default is used
