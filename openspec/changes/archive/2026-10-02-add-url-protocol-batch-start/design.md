# Design

## Context

See `proposal.md` (Why) for motivation. Current state, as observed in the code:

- `Deeplink/DeeplinkInstaller` registers exactly one scheme (`multi-clod`, via `DeeplinkProtocol.UriScheme`)
  under `HKCU\Software\Classes`, pointing at `Environment.ProcessPath` with `"%1"`. It is called best-effort
  from `App.OnStartup` by the single-instance winner, next to `FromHereInstaller`.
- `Deeplink/DeeplinkUri.TryParse` accepts only `multi-clod://open-session-log?url=...` and returns the
  `url` value; anything else yields `null` from `App.ParseActivationArgument`, which the app treats as
  "just come to the foreground". That is why malformed links fail silently today.
- `ActivationRequestKind { FromHere, Deeplink }` / `ActivationRequestQueue` buffer requests until
  `MainWindow` attaches `HandleActivationRequest`. A second launch hands its request to the first over
  a named pipe as `"<tag>\t<payload>"` (`"DL"` for deeplinks).
- `MainWindow.OnBatchStart(TreeNodeViewModel parent)` opens `BatchStartWindow`, which loads a workbook
  only through `OnBrowseClick` -> `LoadWorkbookAsync(path)`; sessions are added under `parent` after the
  dialog returns `true`. `ShowModal` already tracks `isModalDialogOpen`.
- `DeeplinkSourceFetcher` already downloads http(s) anonymously (static `HttpClient`, 200 MB cap checked
  against `Content-Length` and bytes read) and copies UNC/local files; `DeeplinkImportStorage` provides a
  per-source temp directory that `SweepOnLaunch` clears on the next start; `DeeplinkProgressWindow`
  shows progress.

## Goals / Non-Goals

**Goals:**
- One place that lists the schemes and one place that maps a link to an action, so adding an action
  later means adding one definition (name, parameters, example) and one handler.
- Every failure of a link is visible and actionable (reason + copyable corrected example).
- Reuse the existing fetcher, temp storage, progress window and Batch Start loader rather than
  re-implement them.

**Non-Goals:**
- Authenticated downloads (SharePoint/ADO sign-in) - a later change.
- Changing the `open-session-log` parameter name (`url`) or behavior; the new action's parameter is
  `uri` as requested, and the docs state the difference plainly.
- Registering schemes machine-wide, or per-build schemes (Debug/Release keep sharing registration,
  as `DeeplinkInstaller` already documents).
- A host allowlist or size limit different from the existing fetcher's.

## Decisions

### D1. `UrlProtocols` registry replaces the hard-coded scheme
A static list of schemes (`multi-clod`, `multiclod`) with a display text each, consumed by a renamed
`UrlProtocolInstaller` (generalized `DeeplinkInstaller`: same best-effort/swallow posture, loops the
list). The argument recognizer in `App.ParseActivationArgument` asks the registry whether an argument's
scheme is registered, so a new scheme is a one-line addition.
*Alternative:* two installer classes - rejected, it is exactly the duplication the user wants avoided.

### D2. `UrlLinkRouter` returns a result, never throws, never returns null
`UrlLinkRouter.Parse(string rawUrl)` -> `UrlLinkResult`, one of `OpenSessionLog(source)`,
`StartBatch(source, projectName?)`, or `Rejected(reason, exampleUrl?)`. Routing key is
`host + path` lower-cased (`open-session-log`, `sessions/start/batch`), independent of scheme. Each
action is described by a small `UrlLinkAction` definition holding its route, parameter names, an
example URL (generated with the `multiclod` scheme) and a parser; the router and the unknown-action
message ("supported actions: ...") both read the same list, so docs, errors and routing cannot drift.
Query parsing handles percent-decoding and rejects duplicate/empty `uri`.
`.xlsx` validation lives in the action's parser: for http(s) use `Uri.AbsolutePath` (so `?sig=` and
`#frag` are ignored); for UNC/local paths and `file://` URIs use the path; case-insensitive.
*Alternative:* keep `DeeplinkUri.TryParse` and add a sibling - rejected, it returns `bool` and cannot
carry "recognized but wrong, here is an example".

### D3. The raw URL travels through activation; parsing happens in `MainWindow`
`ActivationRequestKind.Deeplink` becomes `UrlLink` with the raw URL as `Payload`. `App` only decides
"is this argument one of our schemes" and forwards it; the pipe tag becomes `"URL"`. Parsing in
`MainWindow` (UI thread, after the window exists) is what allows a rejected link to show a dialog -
today's early parse in `App` is the reason errors vanish. Pipe messages with the old `"DL"` tag from a
pre-update instance decode to `null` (foreground only); this only matters for the instant of an
auto-update and is accepted.

### D4. `UrlLinkGate`: one link at a time, only when no modal is open
A UI-free `UrlLinkGate` (unit-testable like `ActivationRequestQueue`) holds a FIFO of pending links,
a `busy` flag covering the whole confirm -> fetch -> Batch Start flow (which spans awaits and a
non-modal progress window, so `isModalDialogOpen` alone is not enough), and a `canRun` predicate.
`MainWindow` offers each link to the gate and calls `Drain()` from `ShowModal`'s `finally` (via
`Dispatcher.BeginInvoke`, so the closing dialog finishes first). `HandleActivationRequest` still
restores/activates the window immediately, so the user sees the app react even though the link's
dialog waits.
*Alternative:* drop links when busy - rejected by the user in favor of queuing.

### D5. Start-batch flow
1. Router yields `StartBatch(source, project?)`; `Rejected` -> error dialog (D7).
2. `StartBatchConfirmWindow`: shows the source, a warning line when scheme is not https (http ->
   "not encrypted", UNC/local -> "local file"), and a project `ComboBox` (existing projects, then
   "New project..." with a name `TextBox`). Preselection rules are in the spec. New names are validated
   with `controller.ValidateProjectName(name, excludingSelf: null)`; OK is disabled while invalid.
   Returns `StartBatchChoice(ExistingProject | NewProjectName)`.
3. On OK: `DeeplinkImportStorage.GetImportDirectory(key)` + `DeeplinkSourceFetcher.FetchToFileAsync` with
   `DeeplinkProgressWindow`. After the fetch, a cheap ZIP-signature check (`PK`) converts "the server
   returned a sign-in/HTML page" into the explicit message "did not return an Excel workbook (is it behind
   a sign-in?)" instead of a generic workbook-parse error.
4. `MainWindow.RunBatchStart(resolveParent, preloadPath)` - the body of today's `OnBatchStart`, refactored
   so the right-click path calls it with `() => parent` and no preload, and the link path calls it with the
   chosen project and the downloaded file. The project for a "new" choice is created by a
   `resolveParent` delegate that is only invoked *after* `ShowModal(dialog) == true`, which is what makes
   "created only when sessions start" hold without any rollback code.
5. `BatchStartWindow` gains an optional `preloadWorkbookPath` constructor argument; its `Loaded` handler
   calls the existing `LoadWorkbookAsync`, so validation and error text are identical to a browse.

### D6. Error dialog
`UrlLinkErrorWindow(title, reason, exampleUrl?)` with a "Copy example" button
(`Clipboard.SetText`, wrapped for the `COMException` clipboard-busy failure) shown only when an example
exists. Rejected-with-example is used when the route matched but parameters are wrong; unknown routes
list supported actions without a single example. Fetch/parse failures reuse the same window without an
example. `DeeplinkImportException` messages already carry the reason text.

### D7. Docs
`docs/url-protocols.md` is the single description of schemes/actions/parameters/errors. The existing
`README.md` deeplink section becomes a short pointer to it, and `CLAUDE.md`'s feature overview gets one
sentence plus the link, so the docs have one home.

## Risks / Trade-offs

- [A link can name a UNC/local path, which makes the app read a file the link author chose] ->
  Nothing is read before confirmation, the confirm dialog shows the exact source with a warning line,
  only `.xlsx` is accepted, and the Batch Start grid shows every row (sessions start only on Start
  Sessions). Docs state links are untrusted input.
- [Both schemes registered means `multiclod://` may collide with another app's handler] -> Per-user
  registration only; the last app to launch wins, same accepted trade-off as today's Debug/Release note.
- [Malformed `open-session-log` links now produce a dialog where they used to do nothing] -> Intended
  and called out in the spec; no valid link changes behavior.
- [Anonymous-only fetch will fail on most corporate SharePoint links] -> The error says the status code
  and the sign-in hint; authentication is an explicit non-goal for this change.
- [Pipe tag rename] -> Brief mixed-version window during auto-update degrades to "foreground only".
