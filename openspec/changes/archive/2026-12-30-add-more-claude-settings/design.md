# Design

## Context

See proposal.md for motivation. `add-claude-settings` introduced `ClaudeChoiceSetting`, where a top-level setting with fixed choices needs a declaration and a `ClaudeChoiceRow`. Eight of the nine settings fit that as it is. The ninth is inside `permissions`, which only `SaveDefaultPermissionMode` can edit today.

Constraints from Claude's documentation (settings reference and Remote Control, read 2026-12-29 and 2026-12-30):

- `timeFormat` accepts four presets, or a pattern containing `%`. Any other value counts as automatic.
- An absent `viewMode` is not the same as `default`: Claude then uses the `verbose` setting and the last `/focus` choice.
- `blockWritesOutsideWorkingDirectories: false` means the same as an absent value. A `true` in any settings file applies.
- The default of `workflowSizeGuideline` depends on the plan, and that of `remoteControlAtStartup` on the organization.

## Goals / Non-Goals

**Goals:**
- Add these settings with the existing mechanism, without special cases in the view.

**Non-Goals:**
- Showing what a default that varies currently resolves to.

## Decisions

### 1. Keys inside `permissions`

Extract the existing set-or-remove logic for `permissions.defaultMode` into a method that takes the key inside `permissions`, and use it for both settings. It already keeps other permissions and removes an empty `permissions` object. The snapshot reads the new value next to `DefaultPermissionMode`.

*Alternative:* general support for paths of any depth. Rejected, since only `permissions` needs it and `attribution` has its own rules.

### 2. The block offers "Default (off)" and "On"

There is no separate "Off", because false has no effect of its own. False is declared as equivalent to the default, as `default` already is for output styles.

### 3. Labels for defaults that aren't fixed

"Default (on)" would be wrong for some users, so these defaults are described instead: "Not set (Claude uses your last view)", "Default (depends on your plan)" and "Claude's default".

### 4. Custom time patterns

`DescribeOtherText` may return nothing, meaning "not recognized". For `timeFormat` it describes text containing `%` as a custom format, and leaves everything else unrecognized. Entering a pattern isn't offered, since `/config` doesn't offer it either.

### 5. Order of the two changes

Implement `add-settings-categories` first, so the new rows go straight into their categories. If this change is implemented first, the rows go under the existing headings, with a new "Display" heading, and move with the others later.

## Risks / Trade-offs

- [The block also stops Claude from managing worktrees, which can look like a fault] → The explanation says so. Worktrees that Multi-Clod creates are not affected, because Multi-Clod runs git itself.
- [Remote Control makes sessions reachable from other devices] → It is never on unless the user chooses it or Claude's own default applies, and the explanation says who can see the sessions.
- [Older Claude versions don't know some keys] → As before, the app only writes what the user chooses.

## Migration Plan

None needed.
