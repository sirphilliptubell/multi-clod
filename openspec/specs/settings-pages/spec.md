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

### Requirement: Settings categories
Each settings page SHALL list its categories to the left of its settings, and every setting SHALL belong to exactly one category. Selecting a category SHALL mark it as selected and show only that category's settings. The page's title, scope text and any file error SHALL stay visible whichever category is selected.

#### Scenario: Opening a page for the first time
- **WHEN** a settings page is shown for the first time since the app started
- **THEN** its first category is selected and only that category's settings are shown

#### Scenario: Selecting a category
- **WHEN** the user selects "Worktrees" on the Multi-Clod page
- **THEN** only the worktree settings are shown, starting from the top

#### Scenario: Page list is kept
- **WHEN** either settings page is shown
- **THEN** the "Multi-Clod" and "Claude" entries are still listed in the middle panel, with the categories to their right

#### Scenario: Unusable Claude settings file
- **WHEN** Claude's settings file cannot be read
- **THEN** the error is visible in every category, and the user can still select categories and search

### Requirement: Selected category is remembered
Each page SHALL remember its own selected category while the app is running.

#### Scenario: Switching between pages
- **WHEN** the user selects "Git" on the Claude page, opens the Multi-Clod page and returns to the Claude page
- **THEN** "Git" is still selected

### Requirement: Search filters the page
Each page SHALL have a search box above its categories. While it contains text, the page SHALL show every matching setting on that page, from all categories, under its category's name, and list only the categories with matches. The filter SHALL update as the user types.

#### Scenario: Matches in several categories
- **WHEN** the user searches the Multi-Clod page for "session"
- **THEN** matching settings from every category are shown under their category names, and categories without a match are not listed

#### Scenario: Narrowing the results
- **WHEN** a search has matches in several categories and the user selects one of them
- **THEN** only the matches in that category are shown

#### Scenario: No matches
- **WHEN** no setting on the page matches
- **THEN** the page says that nothing on this page matches the search

#### Scenario: Changing a found setting
- **WHEN** the user changes a setting shown by a search
- **THEN** it is saved as usual and the results stay as they are

### Requirement: What search matches
A setting SHALL match when every word of the search appears, in any order and ignoring case, in its title, explanation, category name, the options it offers or, for a Claude setting, its name in the settings file. Leading, trailing and repeated spaces SHALL be ignored.

#### Scenario: Several words
- **WHEN** the user searches the Multi-Clod page for "delete worktree"
- **THEN** settings containing both words are shown, and those with only one are not

#### Scenario: Name in the file
- **WHEN** the user searches the Claude page for `cleanupPeriodDays`
- **THEN** the session history setting is shown

#### Scenario: Option
- **WHEN** the user searches the Claude page for "sonnet"
- **THEN** the default model setting is shown

#### Scenario: Category name
- **WHEN** the user searches the Multi-Clod page for "backups"
- **THEN** every setting in the Backups category is shown

### Requirement: Dependent settings are shown with what they depend on
When a search matches a setting that is only available while another is on, the page SHALL also show the setting it depends on.

#### Scenario: Matching a dependent setting
- **WHEN** a search matches "Require clean worktrees before deletion" but not "Delete worktrees when sessions are deleted"
- **THEN** both are shown

### Requirement: Clearing the search
The user SHALL be able to clear the search with a button in the search box or by pressing Escape in it. Clearing it SHALL return to the category selected before the search, or to the one selected during it. Leaving the page SHALL also clear the search.

#### Scenario: Clearing without choosing a category
- **WHEN** "Git" is selected, the user searches, and then presses Escape
- **THEN** the search box is empty and all of "Git" is shown again

#### Scenario: Clearing after choosing a category
- **WHEN** the user searches, selects "Updates" among the results and clears the search
- **THEN** all of "Updates" is shown

#### Scenario: Leaving the page
- **WHEN** the user searches, opens the other page and returns
- **THEN** the search box is empty

### Requirement: Keyboard access to categories and search
While a settings page is shown, Ctrl+F SHALL move the focus to its search box. The categories SHALL be selectable with the arrow keys.

#### Scenario: Ctrl+F
- **WHEN** the user presses Ctrl+F on the Claude page
- **THEN** the search box has the focus and any text in it is selected

#### Scenario: Arrow keys
- **WHEN** a category has the focus and the user presses the Down key
- **THEN** the next listed category is selected and its settings are shown

### Requirement: Hiding a setting does not lose input
Selecting a category or searching SHALL treat a text field that becomes hidden as left: valid input is saved, and invalid input is discarded.

#### Scenario: Valid input
- **WHEN** the user types a response language and selects another category without pressing Enter
- **THEN** the language is saved

#### Scenario: Invalid input
- **WHEN** the user enters 0 as a custom retention period and selects another category
- **THEN** the file is not changed, and returning to the category shows the value in effect

### Requirement: Settings remain usable in a narrow window
At the app's default window size, every setting SHALL be fully visible across its width. In a narrower window, the settings SHALL shrink to fit beside the categories instead of being cut off, down to 300 pixels for the settings themselves.

#### Scenario: Default size
- **WHEN** the app is at its default size and any category is shown
- **THEN** no text or control is cut off at the right edge
