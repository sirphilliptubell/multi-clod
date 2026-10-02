# Spec Delta

## ADDED Requirements

### Requirement: Opening with a preloaded workbook
The Batch Start window SHALL be openable with a workbook already loaded and a target project
already chosen, producing the same grid, validation and Start Sessions behavior as when the user
opens the window from a Project node's "Batch Start..." and browses to that workbook. A failure to
load the preloaded workbook SHALL be reported with the same messages as a failed browse.

#### Scenario: Preloaded workbook shows in the grid
- **WHEN** the window is opened with a valid workbook preloaded
- **THEN** the grid shows that workbook's rows and every row is validated as if browsed

#### Scenario: Preloaded workbook with bad headers
- **WHEN** the window is opened with a workbook whose headers do not match the template
- **THEN** the window shows the same header error as for a browsed file and the grid stays empty

### Requirement: Target project that does not exist yet
When Batch Start is opened for a project that has not been created yet, the system SHALL create
that project only when Start Sessions is accepted, immediately before adding the batch's sessions
under it, and SHALL leave the session tree unchanged if the window is closed without starting.

#### Scenario: Start under a not-yet-created project
- **WHEN** the window was opened for a not-yet-created project "Foo" and the user clicks Start
  Sessions
- **THEN** project "Foo" is created and the batch's sessions become its children

#### Scenario: Close without starting
- **WHEN** the window was opened for a not-yet-created project "Foo" and is closed without
  starting
- **THEN** no project "Foo" is created
