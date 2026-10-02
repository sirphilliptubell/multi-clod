# Proposal

## Why

multi-clod can already be driven by a `multi-clod://open-session-log?url=...` link, but that support
is one hard-coded scheme with one hard-coded action, and malformed links silently just bring the
window forward. People who generate Batch Start workbooks elsewhere (a build, a portal, a chat
message) have no way to hand one to the app short of downloading it and browsing to it by hand.
Adding a second action is the right moment to make link handling a real, documented extension
point rather than a second special case.

## What Changes

- Introduce a single registry of URL schemes and a single router of link actions. Both `multi-clod://`
  (existing) and `multiclod://` (new, no hyphen) are registered, and **every** action works on
  **both** schemes.
- Move the existing `open-session-log` action onto the router with its behavior unchanged.
- Add the `sessions/start/batch` action:
  `multiclod://sessions/start/batch?uri=<source>[&project=<name>]`.
  - `<source>` is an http(s) URL, a UNC path or a local path, and its path must end in `.xlsx`.
  - The app shows one confirm dialog containing the source, a warning line for any non-https
    source, and a project picker (preselected from `project=` when it names an existing project,
    otherwise with a "New project..." entry, prefilled from `project=` when that name is unknown).
  - On confirm the workbook is fetched anonymously, then the Batch Start window opens under the
    chosen project with the workbook already loaded. The user still reviews the grid and clicks
    Start Sessions. A project that was chosen as "new" is only created once sessions actually start.
- Any link that cannot be acted on (unknown action, missing/invalid parameters, source not ending in
  `.xlsx`, fetch failure, unreadable workbook) brings the app forward and shows an error dialog with
  the reason. When the path is recognized but the query is wrong, the dialog shows a corrected
  example URL with a button that copies it to the clipboard. This replaces today's silent no-op for
  malformed `open-session-log` links too.
- Links that arrive while a modal dialog is open (or before the main window exists) are queued and
  handled one at a time once no modal is showing.
- Add `docs/url-protocols.md` documenting both schemes, every action, parameters, error behavior and
  the security stance (links are untrusted input). The existing deeplink section in `README.md`
  points there instead of duplicating it.

## Capabilities

### New Capabilities

- `url-protocols`: scheme registration, link routing, error reporting, queuing and the
  `open-session-log` and `sessions/start/batch` actions' link-level contract.

### Modified Capabilities

- `batch-start`: the Batch Start window can be opened with a workbook already loaded (from a link)
  and can place its sessions under a project that does not exist yet.

## Impact

- `src/MultiClod.App/Deeplink/*` (installer, protocol constants, URI parser) and
  `Activation/*` (request kind, queue), `App.xaml.cs` (argument parsing, pipe encoding),
  `MainWindow.xaml.cs` (activation handling, `OnBatchStart`), `BatchStart/BatchStartWindow*`.
- New confirm dialog, error dialog and project picker UI.
- Registry: `HKCU\Software\Classes\multiclod` is added alongside `multi-clod`. Debug and Release
  continue to share one registration per scheme.
- Docs: new `docs/url-protocols.md`, `README.md` deeplink section trimmed to a pointer.
- No new package dependencies (the existing `HttpClient`-based fetcher is reused).
