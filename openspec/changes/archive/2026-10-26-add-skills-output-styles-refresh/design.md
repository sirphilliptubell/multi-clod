# Design

## Context

`MainWindow.xaml` declares a static `ContextMenu` on `SkillsGroupHeader` and `OutputStylesGroupHeader`
with a single "Add new" item. `RebuildSkillsList()` / `RebuildOutputStylesList()` in `MainWindow.xaml.cs`
already do a full rescan, reassign `ItemsSource`, and update the empty text and header dimming; they are
currently invoked on first load and after editor saves. See proposal.md - Why.

## Goals / Non-Goals

**Goals:**
- Expose the existing rebuild methods through a "Refresh" menu item on both headers.

**Non-Goals:**
- File-system watching / automatic refresh.
- Refresh on the session sub-panel's repo-local Skills/Output Styles menus, or on the Context tree.
- Preserving list selection across a refresh.

## Decisions

- **Menu placement: header menus only.** The request names the menus that hold "Add new"; the list
  `ContextMenu`s are per-item ("Explore to") and only populated when an item is selected, so they are
  left alone. Alternative (also adding Refresh to the list menus) rejected as scope creep; it is a
  trivial follow-up.
- **Item order: "Add new" then "Refresh".** Static XAML `MenuItem`, matching the existing style.
- **Reuse `Rebuild*List` directly** rather than `Ensure*Loaded` (which is a once-per-run no-op).
- **No editor interaction.** Rebuilding replaces `ItemsSource`, which clears the list's selection but
  does not touch the editor view or its dirty state, the same as the existing post-save rebuild. So no
  `TryNavigateAwayFromActiveEditor` call is needed.

## Risks / Trade-offs

- [Selection highlight clears while the editor still shows that item] → Same behavior as post-save
  rebuilds today; acceptable.
