# context-skills-lists Specification

## Purpose

Defines how the personal Skills and Output Styles lists on the Context / Skills page are populated and
how users can manually update them from their header context menus.

## Requirements

### Requirement: Refresh personal skills list
The Skills group header's context menu SHALL offer a "Refresh" item, alongside "Add new", that
re-scans the personal skills directory and replaces the displayed list with the result.

#### Scenario: Skill added outside the app
- **WHEN** a new skill folder is created under the personal skills directory while the app is running and the user chooses "Refresh" from the Skills header menu
- **THEN** the new skill appears in the Skills list

#### Scenario: Skill removed outside the app
- **WHEN** a listed skill is deleted from disk and the user chooses "Refresh"
- **THEN** the skill no longer appears in the list

#### Scenario: All skills removed
- **WHEN** the personal skills directory has no skills after a refresh
- **THEN** the list shows the "No skills found" message and the Skills header is dimmed

### Requirement: Refresh personal output styles list
The Output Styles group header's context menu SHALL offer a "Refresh" item, alongside "Add new",
that re-scans the personal output styles directory and replaces the displayed list with the result.

#### Scenario: Output style added outside the app
- **WHEN** a new output style file is created under the personal output styles directory while the app is running and the user chooses "Refresh" from the Output Styles header menu
- **THEN** the new output style appears in the Output Styles list

#### Scenario: All output styles removed
- **WHEN** the personal output styles directory has no output styles after a refresh
- **THEN** the list shows the "No output styles found" message and the Output Styles header is dimmed

### Requirement: Refresh does not disturb the open editor
Choosing "Refresh" SHALL NOT close, reload or discard unsaved changes in whatever document is currently open in the canvas.

#### Scenario: Refresh with unsaved edits
- **WHEN** a skill is open in the editor with unsaved changes and the user chooses "Refresh"
- **THEN** the editor keeps its content and no unsaved-changes prompt is shown
