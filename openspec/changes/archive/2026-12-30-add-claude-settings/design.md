# Design

## Context

See proposal.md for motivation. Current state:

- `ClaudeUserSettingsStore` loads a snapshot and has one save method per key. All saves go through `Edit`, which re-reads the file, changes the JSON DOM and writes atomically.
- `ClaudeSettingsView` fills its controls in `Show`, guards them with `suppressChangeEvents`, and saves through `Save`, which reloads afterwards so a failed save reverts the controls.
- Uncommitted input is tracked by one flag, `hasPendingCustomRetention`, which also blocks `Reload`.
- `OutputStyleDiscoveryService.ScanPersonalOutputStyles` returns each personal style's name, taken from its frontmatter or else its file name. Claude resolves names the same way.

Constraints from Claude's documentation (settings reference, output styles and model configuration, read 2026-12-29):

- `outputStyle` is case-sensitive in the file. `default` means no style.
- `attribution` accepts `false` since v2.1.281. Older versions reject that value and skip the whole file.
- `includeCoAuthoredBy: false` is ignored once `attribution.commit` or `attribution.pr` is set.
- `/config` and `/model` write some of these keys too, so values change outside the app.

## Goals / Non-Goals

**Goals:**
- Adding another on/off or fixed-choice setting takes one declaration and one row in the view.
- Keep all value logic free of WPF so it can be unit tested.

**Non-Goals:**
- Generating the page from Claude's JSON schema.
- Moving retention and permission mode to the new mechanism. They have their own rules and work today.

## Decisions

### 1. Declare simple settings as data

Add a WPF-free `ClaudeChoiceSetting`: the JSON key, the default's label, and the known choices (JSON value and label). On/off settings are the same type with `true` and `false` choices. One static list declares all the simple settings.

The snapshot exposes a raw value per declared key, distinguishing absent from present. The store gets one generic method to set or remove a top-level key. Model, language and output style use that method too.

*Alternative:* a property and save method per key, as today. Rejected because eight near-identical settings would add a lot of repetition. A schema-driven page was rejected because labels, explanations and grouping need to be written by hand.

### 2. Dropdowns, not checkboxes

A checkbox can't show "not set" separately from "set to the default value", and the page already makes that distinction for retention. Each on/off setting is a dropdown with "Default (on)", "On" and "Off".

A small reusable row control holds the title, dropdown and explanation. It adds a "(not recognized)" entry for unknown values, as the permission mode dropdown does now, and reports a choice only when the user makes it.

### 3. A shared text field for model and language

Add a reusable text field control that owns its uncommitted state, commits on Enter or on losing focus, and can restore its initial text. Refreshing the page skips each field, including retention's, that has uncommitted input, and updates everything else. `CommitPendingEdit` covers all of them.

Model uses a dropdown with "Custom...", which reveals the field, for the same reasons as retention. Language uses the field alone, because Claude accepts any text.

The same rule covers the refresh after a save: a field gives up its uncommitted state only when it is itself saved or abandoned, so saving one setting can't drop text typed for another.

### 4. Model choices are aliases

Offer `opus`, `sonnet`, `haiku`, `fable` and `opusplan`. Aliases follow new releases, so the list doesn't need updating per version. The page doesn't check whether the user's account has access to a model.

### 5. Attribution has its own type

Add a WPF-free `ClaudeAttribution` that interprets `attribution` and `includeCoAuthoredBy` together, giving a state for each part: default, off, custom text, or unrecognized (and, for the session link, on).

Before an attribution edit, the store normalizes the DOM within the same `Edit`:

1. `attribution: false` becomes `{ "commit": "", "pr": "", "sessionUrl": false }`.
2. If `includeCoAuthoredBy` is false and neither text is set, both texts become empty.
3. `includeCoAuthoredBy` is removed.

Then the requested part is set or removed, and an empty `attribution` object is removed. Without this, restoring only commit credit would be impossible or would silently change the other parts. The app never writes `attribution: false`, because older Claude versions would then ignore the whole file.

If `attribution` is some other non-object value, all three parts show it as not recognized, and choosing a value replaces it.

Commit and pull request credit offer "Default (on)" and "Off". There is no separate "On", because the default text can only be expressed by leaving the key out. "Custom text" appears only when the file has some.

### 6. Output styles are scanned on each reload

`Reload` already runs when the page is shown and when the window is activated. Scanning one flat folder of small files then is cheap and picks up new styles without a watcher. The folder scanned is the one beside the settings file being edited, because that is the one Claude uses with it. This differs from `ClaudeOutputStylesDirectory` only when `CLAUDE_CONFIG_DIR` is set. If the scan fails, the page still offers the built-in styles. A personal style with the same name as a built-in one is listed once. The value `default` is shown as the default choice.

### 7. Duplicate keys inside `attribution`

`JsonObject` reports duplicate keys only when an object is first used. `Read` forces that check for `attribution`, as it does for `permissions`, so such a file is reported as unusable instead of failing during a save.

## Risks / Trade-offs

- [Claude changes a default] → The key is absent, so behavior stays correct and only the label is outdated.
- [Claude adds or renames values] → Unknown values are shown and kept. New ones need a one-line change.
- [A project's settings or an environment variable override a value] → The page's scope text is extended to say that project or managed settings can take precedence for any setting.
- [The page gets long] → Group headings in the existing scrolling layout. Search or tabs can wait until there are many more settings.
- [Older Claude versions don't know some keys] → The documentation describes no harm from unknown keys, and the app only writes what the user chooses.

## Migration Plan

None needed. Rolling back leaves valid Claude settings in the file.
