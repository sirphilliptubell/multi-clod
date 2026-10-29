# claude-md-backups Specification

## Purpose

Protects against loss or corruption of the user-level `CLAUDE.md` and its imported files by keeping a timestamped history of every distinct version the app observes.

## Requirements

### Requirement: Backup setting
The system SHALL provide a Settings toggle, on by default, that enables CLAUDE.md backups. The setting SHALL persist across launches and take effect without restarting the app.

#### Scenario: Default state
- **WHEN** the app runs with no previously saved settings
- **THEN** CLAUDE.md backups are enabled

#### Scenario: Turning the setting off
- **WHEN** the user turns the toggle off
- **THEN** no further backups are written while it remains off

#### Scenario: Turning the setting back on
- **WHEN** the user turns the toggle on
- **THEN** the current content of each file is backed up immediately, subject to duplicate skipping

### Requirement: Backup on startup
While the setting is on, the system SHALL back up the current content of the user-level CLAUDE.md (honoring CLAUDE_CONFIG_DIR) and each file in its recursive `@import` tree when the app starts.

#### Scenario: First launch with an existing file
- **WHEN** the app starts, the setting is on, and no backups exist
- **THEN** a backup of the current CLAUDE.md is written

#### Scenario: Missing file
- **WHEN** the app starts and CLAUDE.md does not exist
- **THEN** no backup is written and no error is shown

### Requirement: Backup on change
While the setting is on and the app is running, the system SHALL write a new backup of a file whenever its content changes. Rapid successive change notifications for one save SHALL result in a single backup.

#### Scenario: File edited
- **WHEN** CLAUDE.md is modified by any program while the app is running
- **THEN** a backup containing the new content is written

#### Scenario: Truncated file
- **WHEN** CLAUDE.md is truncated to empty
- **THEN** a backup of the empty content is written and earlier backups remain untouched

#### Scenario: File deleted
- **WHEN** CLAUDE.md is deleted
- **THEN** no backup is written and earlier backups remain untouched

#### Scenario: Import tree changes
- **WHEN** an edit to CLAUDE.md adds an `@import` of another file
- **THEN** that file is backed up and subsequently watched for changes

### Requirement: Duplicate skipping
The system SHALL NOT write a backup whose content is identical to the newest existing backup of the same file.

#### Scenario: Restart without edits
- **WHEN** the app starts and CLAUDE.md matches its newest backup
- **THEN** no new backup is written

#### Scenario: Save without changes
- **WHEN** CLAUDE.md is re-saved with identical content
- **THEN** no new backup is written

### Requirement: Backup location and naming
The system SHALL store backups under `backups/claude.md/` in the app data directory (`~/.multi-clod`, or `MULTICLOD_DATA_DIR` when set). The top-level file SHALL be saved as `claude.{timestamp}.md`, where the timestamp is UTC in the sortable form `yyyyMMddTHHmmssZ`. Each imported file SHALL be saved in its own subfolder under `imports/`.

#### Scenario: Top-level backup name
- **WHEN** CLAUDE.md is backed up at 2026-10-28 15:30:12 UTC
- **THEN** the file `backups/claude.md/claude.20261028T153012Z.md` is created

#### Scenario: Import backup location
- **WHEN** an imported file is backed up
- **THEN** it is written inside a subfolder of `backups/claude.md/imports/` unique to that file's full path, with the same timestamped naming

#### Scenario: Same-second collision
- **WHEN** two different versions of one file are backed up within the same second
- **THEN** neither overwrites the other

### Requirement: Retention
The system SHALL keep all backups and SHALL NOT delete or overwrite any existing backup.

#### Scenario: Many versions
- **WHEN** a file has been backed up many times
- **THEN** every earlier backup is still present
