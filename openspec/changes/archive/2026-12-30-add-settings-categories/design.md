# Design

## Context

See proposal.md for motivation. Current state:

- `SettingsView` and `ClaudeSettingsView` are each a `ScrollViewer` around one `StackPanel` (maximum width 480) with bold headings between groups. Their code-behind uses many named controls directly.
- `MainWindow` shows one view at a time next to `SettingsPageList`, which stays as it is.
- `ClaudeSettingsView.CommitPendingEdit` saves or drops uncommitted text when the page is left.
- At the default window size, the canvas is about 700 pixels wide. Some dropdowns have a minimum width of 340 or 440.
- This change builds on `add-claude-settings`, which is implemented but not yet archived.

## Goals / Non-Goals

**Goals:**
- One layout shared by both pages, so they look and behave the same.
- Adding a setting needs no search or category registration beyond its place in the XAML.
- Existing named controls and event handlers keep working.

**Non-Goals:**
- Creating settings controls from data.
- Fuzzy matching, ranking, or highlighting matched text.

## Decisions

### 1. Filter by visibility, without moving controls

All settings stay in one visual tree. Selecting a category or searching only changes the `Visibility` of categories and settings. Controls keep their state, names and handlers, and the existing load and save code doesn't change.

*Alternative:* one view per category, swapped in and out. Rejected because it would split the code-behind and need separate handling for search results.

### 2. Templated controls, not user controls

Add three lookless controls with their templates in a shared resource dictionary:

- `SettingsPageLayout`: header, search box, category list, scrolling content and the "no matches" text
- `SettingsCategory`: a title and its settings
- `SettingItem`: one setting, with its title and explanation and whatever controls it needs

WPF doesn't allow `x:Name` on elements placed inside a `UserControl` that has its own XAML. Both pages rely on named controls, so these have to be templated controls.

By default, WPF keeps the text in a template, and everything but the items in an items control, from screen readers. The controls provide their own automation peers, so that the search box, categories, titles and explanations can be read.

### 3. Categories are one flat list

The user described a tree. With seven or eight categories of one to eight settings each, a second level would only add clicks, so the list has one level. `SettingsCategory` could gain a parent later without changing the settings themselves.

### 4. Search text comes from the setting itself

Each `SettingItem` contributes its title, its explanation and any text and options among its controls, read from the controls themselves. Settings on the Claude page also give their name in the file as `Keywords`. `ClaudeChoiceRow` becomes a `SettingItem` with a dropdown.

Text is collected each time the filter runs. The pages are small, and this way lists that change at runtime, such as personal output styles, are always current. An unrecognized value shown in a dropdown can be found too.

### 5. WPF-free filter logic

`SettingsFilter` takes the categories, their settings' texts and dependencies, the search text and the selected category. It returns which categories to list and which settings to show. The controls only apply the result. All matching rules can then be unit tested.

Dependencies are declared on `SettingItem` as `DependsOn`, naming the parent setting. They are followed all the way up, because the worktree settings are three levels deep. A parent that is shown only for this reason keeps its category listed.

### 6. Selection during a search

Starting a search clears the visible selection, so results from all categories appear, and remembers the previous category. Selecting a category narrows the results and replaces the remembered one. If further typing removes the selected category from the results, the page shows all results again rather than an empty page.

### 7. Hidden fields are committed first

`SettingsPageLayout` raises an event before it changes what is visible. `ClaudeSettingsView` handles it with the existing `CommitPendingEdit`, which now also reloads if it discarded something, so that the input doesn't reappear. It doesn't reload otherwise, because that would remove the message about a failed save. Typing in the search box has already moved the focus out of the field, so this matters mostly for invalid input. Shortening retention can still open its confirmation, as it does when leaving the page today.

The reload also covers the filter being applied while a save is in progress: a save refreshes values, never the filter, so results don't move while the user works through them.

### 8. Widths

The category column has a fixed width of about 160 pixels. The dropdowns' minimum widths become a stretch up to a maximum, so they shrink with the content.

### 9. Ctrl+F

`MainWindow` handles Ctrl+F only while the Settings section is active, so it doesn't take the shortcut away from an embedded Claude session. The window has Tab navigation turned off for the sake of those sessions, so the Down key moves from the search box to the categories.

## Risks / Trade-offs

- [Users can't scroll through all settings at once anymore] → Search finds anything on the page, and selecting categories with the arrow keys is quick.
- [Settings move: Shift+Enter to Terminal, costs out of Sessions] → Both are found by search, and the README lists the new groups.
- [A search on one page misses a setting on the other] → The "no matches" text says that it covers this page only.
- [Regrouping the XAML could break a handler or the worktree and cost dependencies] → Names and handlers stay the same. A task covers every Multi-Clod setting in the running app.

## Migration Plan

None needed. No stored setting changes, and the selected category isn't saved between runs.
