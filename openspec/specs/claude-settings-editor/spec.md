# claude-settings-editor Specification

## Purpose
Lets users view and edit Claude Code's user-level settings from inside multi-clod, starting with the
auto-mode classifier rules, with explanations of how each setting works and without risking the rest
of the settings file.

## Requirements

### Requirement: Claude Settings rail entry
The system SHALL show a "Claude Settings" entry in the left rail directly below the app "Settings"
entry. Its icon SHALL combine the Claude sunburst (upper left) with the settings gear (lower right),
slightly overlapping, and its tooltip SHALL read "Claude Settings". Selecting it SHALL show the Claude
settings page in the canvas, mark the entry as the active rail item, and hide the other panels, like
the existing rail entries.

#### Scenario: Open the page
- **WHEN** the user clicks the Claude Settings rail entry
- **THEN** the Claude settings page is shown in the canvas and the entry's accent bar is visible
- **AND** no other rail entry's accent bar is visible

#### Scenario: Switch away
- **WHEN** the user then clicks the Sessions rail entry
- **THEN** the Claude settings page is hidden and the Sessions panel and canvas are restored

### Requirement: Target settings file
The system SHALL read and write the user-level Claude `settings.json` in the Claude config directory:
the directory named by the `CLAUDE_CONFIG_DIR` environment variable when set and non-empty, otherwise
`.claude` under the user's profile folder. The page SHALL show the full path of the file it edits. The
system SHALL NOT read or write project or local settings files, because Claude only honors
`autoMode` from user, managed, or command-line settings.

#### Scenario: Default location
- **WHEN** `CLAUDE_CONFIG_DIR` is not set
- **THEN** the page edits `settings.json` under the user's `.claude` folder and displays that path

#### Scenario: Overridden location
- **WHEN** `CLAUDE_CONFIG_DIR` points at another folder
- **THEN** the page edits that folder's `settings.json` and displays that path

#### Scenario: File does not exist
- **WHEN** the settings file does not exist and the user has not changed anything
- **THEN** the page shows every list empty and every toggle off, and no file is created

### Requirement: Auto mode classifier section
The system SHALL provide an "Auto mode classifier" section on the page that shows and edits the
`autoMode` block: the four lists `environment`, `allow`, `soft_deny`, and `hard_deny`, and the boolean
`classifyAllShell`. The section SHALL explain, in the page, what auto mode's classifier is, what each
list and the boolean do, that entries are plain-language prose rather than patterns, and the order in
which rules are applied: `hard_deny` is checked first and cannot be overridden, then `soft_deny`
(which is blocked unless the user explicitly asked for the action or an `allow` entry covers it), then
`allow`, then explicit user intent.

#### Scenario: Existing values are shown
- **WHEN** the settings file has `autoMode.environment` with two entries and `autoMode.hard_deny` with
  one entry
- **THEN** the page lists those two environment entries and that one hard-deny entry, and the other
  lists are empty

#### Scenario: Each control is explained
- **WHEN** the section is shown
- **THEN** each list and the classifyAllShell toggle has visible explanatory text, and the precedence
  order is stated once for the whole section

### Requirement: Edit list entries
For each of the four lists the system SHALL let the user add an entry, edit an entry's text in place,
and remove an entry. A change SHALL be saved to the settings file immediately. Entries the user did
not touch SHALL keep their text and order. Blank entries SHALL NOT be added, and adding text identical
to an existing entry in the same list SHALL leave the list unchanged.

#### Scenario: Add an entry
- **WHEN** the user adds "Trusted bucket: s3://acme-builds" to the environment list
- **THEN** that text is appended to `autoMode.environment` in the file, after the existing entries,
  and appears in the page's list

#### Scenario: Edit an entry in place
- **WHEN** the user changes the second of three entries in `soft_deny`
- **THEN** only the second entry's text changes in the file; the first and third are unchanged and
  keep their positions

#### Scenario: Remove an entry
- **WHEN** the user removes an entry from `allow`
- **THEN** that entry is gone from `autoMode.allow` in the file and the other entries are unchanged

#### Scenario: Remove the last entry
- **WHEN** the user removes the only entry of a list
- **THEN** the page shows an empty list and the file no longer contains an empty array or an empty
  `autoMode` object for what is left of it

#### Scenario: Blank or duplicate entry
- **WHEN** the user tries to add blank text, or text identical to an entry already in that list
- **THEN** nothing is written and the list is unchanged

### Requirement: Built-in defaults toggle
Each of the four lists SHALL have an "Include built-in defaults" toggle that reflects whether the list
contains the entry `"$defaults"`. Turning it on SHALL add `"$defaults"` to the list; turning it off
SHALL remove it. The `"$defaults"` entry SHALL NOT appear as an ordinary editable row. The page SHALL
explain that leaving a list without `"$defaults"` replaces Claude's built-in rules for that list
instead of extending them, and SHALL warn about this when the toggle is off for a list that has
entries.

#### Scenario: Enable defaults
- **WHEN** the user turns on "Include built-in defaults" for `soft_deny`
- **THEN** `"$defaults"` is added to `autoMode.soft_deny` in the file and the toggle shows on

#### Scenario: Defaults are not an ordinary row
- **WHEN** a list in the file contains `"$defaults"` and two other entries
- **THEN** the page shows the toggle on and exactly two entry rows

#### Scenario: Replacement warning
- **WHEN** a list has entries and its defaults toggle is off
- **THEN** the page shows a warning that the list replaces the built-in rules

### Requirement: Classify all shell toggle
The system SHALL provide a toggle bound to `autoMode.classifyAllShell`. Turning it on SHALL write
`true`; turning it off SHALL remove the key from the file instead of writing `false`. The page SHALL
explain that when on, every shell command is routed through the classifier and shell allow rules are
suspended.

#### Scenario: Turn on
- **WHEN** the user turns on the toggle
- **THEN** `autoMode.classifyAllShell` is `true` in the file

#### Scenario: Turn off
- **WHEN** the user turns the toggle off
- **THEN** the `classifyAllShell` key is absent from the file

### Requirement: Targeted, non-destructive writes
The system SHALL change only the specific `autoMode` key the user edited. Every other setting in the
file (for example `permissions`, `hooks`, `enabledPlugins`, `model`, and keys unknown to multi-clod)
SHALL keep its value and its relative order. The system SHALL read the file fresh immediately before
each change so edits made to the file outside the app since it was last displayed are not
overwritten. The system SHALL create the file, its folder, and the `autoMode` object only when the
user first adds something that needs them. When a change leaves `autoMode` empty the system SHALL
remove the `autoMode` key rather than leave `{}`. A write SHALL NOT leave a partially written file
behind.

#### Scenario: Other settings are preserved
- **WHEN** the file contains `permissions`, `hooks` and `enabledPlugins` and the user adds an entry to
  `autoMode.environment`
- **THEN** after the write, `permissions`, `hooks` and `enabledPlugins` have exactly the same values
  and order as before, and `autoMode` follows its previous position or is added at the end

#### Scenario: External edit is not overwritten
- **WHEN** another program changes `model` in the file after the page was shown, and then the user
  adds an environment entry
- **THEN** the written file contains the other program's `model` change and the new entry

#### Scenario: First edit creates the structure
- **WHEN** the settings file does not exist and the user adds an entry to `allow`
- **THEN** the folder and file are created and the file contains only `autoMode.allow` with that entry

#### Scenario: Last removal cleans up
- **WHEN** the file's only content under `autoMode` is a one-entry `allow` list and the user removes
  that entry
- **THEN** the file no longer contains an `autoMode` key and its other keys are unchanged

### Requirement: Unreadable or unexpected settings
The system SHALL refuse to write, and SHALL show a clear error on the page naming the file, when the
settings file is not valid standard JSON (including when it contains comments or trailing commas), its
top-level value is not an object, or `autoMode` or one of its lists has an unexpected type (for
example `autoMode` is a string, or a list is an object). While such an error is shown the system SHALL
leave the file byte-for-byte unchanged and SHALL disable the editing controls. A list that contains a
non-string entry SHALL still be editable: the system SHALL show non-string entries as read-only rows
and preserve them on write.

#### Scenario: Invalid JSON
- **WHEN** the settings file contains a syntax error or a comment
- **THEN** the page shows an error that names the file and states the file could not be parsed, the
  editing controls are disabled, and the file is not modified

#### Scenario: Unexpected autoMode type
- **WHEN** `autoMode` in the file is a string
- **THEN** the page shows an error explaining `autoMode` must be an object, the controls are disabled,
  and the file is not modified

#### Scenario: Non-string list entry
- **WHEN** an `allow` list contains a string entry and a number entry
- **THEN** the string entry is editable, the number entry is shown read-only, and adding another entry
  keeps the number entry in the file

#### Scenario: Recovery
- **WHEN** the user fixes the file outside the app and returns to the page
- **THEN** the error clears, the values are shown, and the controls are enabled

### Requirement: Page reflects the file
The system SHALL reload the settings from disk each time the Claude settings page is shown and
provide a way to reload on demand, so the page never shows values older than the last time it was
opened or reloaded. A failed write (for example a locked or read-only file) SHALL show an error on the
page and SHALL revert the displayed value to what is in the file.

#### Scenario: Reload on open
- **WHEN** the file's `autoMode.environment` changes outside the app and the user then navigates to
  the Claude settings page
- **THEN** the page shows the changed list

#### Scenario: Write failure
- **WHEN** the user adds an entry while the settings file is read-only
- **THEN** the page shows an error that the file could not be saved and the list shows only what the
  file contains
