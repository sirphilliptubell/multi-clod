# url-protocols Specification

## Purpose

Lets other tools and people drive multi-clod through `multi-clod://` and `multiclod://` links:
the OS routes a clicked link to the app, which performs a documented action or explains clearly
why it could not.

## Requirements

### Requirement: Two schemes, identical behavior
The system SHALL register both the `multi-clod://` and `multiclod://` URL schemes for the current
user, and SHALL support every link action on both schemes identically.

#### Scenario: Same action on either scheme
- **WHEN** a user opens `multi-clod://sessions/start/batch?uri=...` and, separately,
  `multiclod://sessions/start/batch?uri=...` with the same parameters
- **THEN** the system performs the same action with the same prompts and result for both

#### Scenario: Registration repairs itself
- **WHEN** the app starts and either scheme's registration is missing or points elsewhere
- **THEN** the system registers it to launch the running app's executable

### Requirement: Links reach the running instance
The system SHALL deliver a link to the already-running app instance when one exists, bringing its
window to the foreground, and SHALL otherwise start the app and then handle the link.

#### Scenario: App already running
- **WHEN** a link is opened while the app is running (possibly minimized)
- **THEN** the existing window is restored and brought forward and no second instance stays open

#### Scenario: App not running
- **WHEN** a link is opened while the app is not running
- **THEN** the app starts, shows its main window, and then handles the link

### Requirement: Link actions are routed by path
The system SHALL identify a link's action by its host and path (not by its scheme), and SHALL
support the actions `open-session-log` and `sessions/start/batch`.

#### Scenario: Known action
- **WHEN** a link's host and path match a supported action
- **THEN** that action's parameters are validated and the action runs

#### Scenario: Unknown action
- **WHEN** a link's host and path match no supported action
- **THEN** the system shows the error described under "Link errors are explained" and lists the
  supported actions

### Requirement: Open session log action unchanged
The system SHALL keep the existing `open-session-log?url=<source>` behavior - fetching a shared
session transcript zip from an http(s) URL, UNC path or local path and opening it read-only -
on both schemes.

#### Scenario: Existing link still works
- **WHEN** a user opens `multi-clod://open-session-log?url=https%3A%2F%2Fexample.com%2Fs.zip`
- **THEN** the system downloads the zip and opens the session in the read-only import window,
  exactly as before this capability existed

### Requirement: Start batch action
The system SHALL support `sessions/start/batch` with a required `uri` parameter (an http, https or
UNC/local path source, percent-encoded in the link) and an optional `project` parameter (a project
name). The `uri` value's path portion, ignoring any query string or fragment, MUST end in `.xlsx`
(case-insensitive). Nothing SHALL be fetched or read before the user confirms.

#### Scenario: Valid link
- **WHEN** a user opens
  `multiclod://sessions/start/batch?uri=https%3A%2F%2Fexample.com%2Fwork%2Fplan.xlsx`
- **THEN** the system shows a confirm dialog naming that source and does not fetch it yet

#### Scenario: Source path does not end in .xlsx
- **WHEN** the link's `uri` points to `https://example.com/plan.csv`
- **THEN** nothing is fetched and the system shows the link error dialog with an example

#### Scenario: Query string after the filename
- **WHEN** the link's `uri` is `https://example.com/plan.xlsx?sig=abc`
- **THEN** the source is accepted because its path ends in `.xlsx`

### Requirement: Confirm dialog and project choice
The system SHALL show a single confirm dialog for a start-batch link containing the source, a
project picker, and OK/Cancel. The picker SHALL list the existing projects and a "New project..."
entry that lets the user type a new name. If `project` names an existing project (case-insensitive)
that project SHALL be preselected. If `project` is absent, the currently selected project SHALL be
preselected, or Uncategorized when none is. If `project` names no existing project, the picker
SHALL start on "New project..." with that name filled in. Nothing SHALL be created by confirming
the dialog alone.

#### Scenario: Project matches
- **WHEN** a link has `project=Payroll` and a project named "payroll" exists
- **THEN** the dialog preselects "payroll" and the user can still pick another project

#### Scenario: Project unknown
- **WHEN** a link has `project=Foo` and no such project exists
- **THEN** the dialog opens on "New project..." with "Foo" filled in and nothing is created yet

#### Scenario: No project given
- **WHEN** a link has no `project` parameter
- **THEN** the dialog preselects the selected project, or Uncategorized if none is selected

#### Scenario: New project name conflicts
- **WHEN** the user types a new-project name that is empty or already exists
- **THEN** OK is disabled and the dialog says why

#### Scenario: Cancel
- **WHEN** the user cancels the confirm dialog
- **THEN** nothing is fetched, read, created or changed

### Requirement: Non-https sources are flagged
The system SHALL display a visible warning line in the confirm dialog when the source is not
https, stating whether it is unencrypted (http) or a local/UNC file.

#### Scenario: Plain http source
- **WHEN** the source is `http://intranet/plan.xlsx`
- **THEN** the dialog shows a warning that the download is not encrypted

#### Scenario: UNC or local source
- **WHEN** the source is `\\server\share\plan.xlsx` or `C:\plans\plan.xlsx`
- **THEN** the dialog shows a warning that it is a local file

#### Scenario: https source
- **WHEN** the source is https
- **THEN** no warning line is shown

### Requirement: Anonymous fetch with limits
The system SHALL fetch http(s) sources without credentials, SHALL read UNC/local sources
directly, SHALL show progress, and SHALL refuse a source larger than the same size limit used by
`open-session-log`. A fetched workbook SHALL be stored in the app's temporary import area and
removed by the next app launch's cleanup.

#### Scenario: Authentication required
- **WHEN** the server answers 401/403/redirects to a sign-in page that is not an `.xlsx`
- **THEN** the system shows an error dialog containing the HTTP status or reason and opens nothing

#### Scenario: Oversized source
- **WHEN** the source exceeds the size limit
- **THEN** the system stops downloading, shows an error dialog, and opens nothing

### Requirement: Batch Start opens with the workbook loaded
After a successful fetch the system SHALL open the Batch Start window for the chosen project with
the workbook already loaded into the grid, as if the user had chosen that project's "Batch
Start..." action and browsed to the file. The system SHALL NOT start any session until the user
clicks Start Sessions in that window.

#### Scenario: Successful link
- **WHEN** the user confirms and the workbook downloads and its headers are valid
- **THEN** the Batch Start window opens under the chosen project showing the workbook's rows, and
  no session has started yet

#### Scenario: Invalid workbook
- **WHEN** the downloaded file is not a valid Batch Start workbook
- **THEN** the system shows the same header/format error the Batch Start window shows for a
  browsed file, and no project is created

### Requirement: New project is created only when sessions start
When the user chose "New project..." the system SHALL create that project only when Start
Sessions in the Batch Start window succeeds, and SHALL create it before adding sessions to it. A
cancelled window, failed fetch or invalid workbook SHALL leave the session tree unchanged.

#### Scenario: Batch started under a new project
- **WHEN** the user chose a new project "Foo" and clicks Start Sessions
- **THEN** project "Foo" appears in the tree and holds the batch's sessions

#### Scenario: Batch cancelled
- **WHEN** the user chose a new project "Foo" and closes the Batch Start window without starting
- **THEN** no project "Foo" exists

### Requirement: Link errors are explained
When a link cannot be acted on - unknown action, missing or malformed parameters, a source that
does not end in `.xlsx`, a fetch failure, or an unreadable workbook - the system SHALL bring the
app to the foreground and show an error dialog stating the reason. When the link's action is
recognized but its parameters are wrong, the dialog SHALL also show a corrected example URL for
that action and a button that copies that example to the clipboard. Validation failures SHALL NOT
cause any fetch.

#### Scenario: Missing uri parameter
- **WHEN** a user opens `multiclod://sessions/start/batch`
- **THEN** the dialog says the `uri` parameter is required and shows an example such as
  `multiclod://sessions/start/batch?uri=https%3A%2F%2Fexample.com%2Fplan.xlsx&project=MyProject`
  with a "Copy example" button

#### Scenario: Copy example
- **WHEN** the user clicks "Copy example"
- **THEN** the example URL is placed on the clipboard

#### Scenario: Malformed open-session-log link
- **WHEN** a user opens `multi-clod://open-session-log` with no `url` parameter
- **THEN** the dialog explains the missing parameter with a copyable example instead of the app
  silently just coming to the foreground

### Requirement: Links wait for a free moment
The system SHALL handle links one at a time and SHALL hold a link that arrives while a modal
dialog is open, or before the main window exists, until no modal dialog is open.

#### Scenario: Link during a dialog
- **WHEN** a start-batch link arrives while the Add Session dialog is open
- **THEN** the app is brought forward, the Add Session dialog is left alone, and the link's
  confirm dialog appears after the Add Session dialog closes

#### Scenario: Several links
- **WHEN** two links arrive while a modal is open
- **THEN** they are handled in the order received, the second only after the first finishes

### Requirement: Links are documented
The repository SHALL contain `docs/url-protocols.md` describing both schemes, every supported
action with its parameters and an example, the error behavior, and that link contents are
untrusted input.

#### Scenario: Docs list the actions
- **WHEN** a reader opens `docs/url-protocols.md`
- **THEN** it lists `open-session-log` and `sessions/start/batch` with parameters and examples
