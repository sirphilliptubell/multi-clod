# Tasks

## 1. Scheme registry and installer

- [x] 1.1 Add a `UrlProtocols` registry listing `multi-clod` and `multiclod` (with display text) and generalize `DeeplinkInstaller` into `UrlProtocolInstaller` that registers every listed scheme with the same best-effort posture; update `App.OnStartup`'s call. Verify with a unit test of the registry-key/command-string builder and, in a throwaway Debug instance (`MULTICLOD_DATA_DIR` set), that both `HKCU\Software\Classes\multi-clod` and `...\multiclod` exist after launch
- [x] 1.2 Add `IsRegisteredScheme(string)` to the registry and use it in `App.ParseActivationArgument` to recognize any single launch argument of either scheme; verify with a unit test covering both schemes, a foreign scheme, and `--from-here`

## 2. Link router

- [x] 2.1 Add `UrlLinkAction` definitions (route, parameter names, example URL using `multiclod`) and `UrlLinkRouter.Parse` returning `OpenSessionLog`, `StartBatch`, or `Rejected(reason, exampleUrl?)`; verify with `UrlLinkRouterTests` for: both schemes route identically, unknown action lists supported actions, missing/empty/duplicate `uri`, percent-decoding, `project=` optional, `.xlsx` check ignoring query/fragment and case, UNC/local/`file://` sources, non-xlsx rejected with example
- [x] 2.2 Port the cases from `DeeplinkUriTests` to the router's `open-session-log` handling (same accepted/rejected inputs, but rejected now carries an example) and delete `DeeplinkUri` and its tests; verify the test project builds and passes

## 3. Activation plumbing and link gate

- [x] 3.1 Rename `ActivationRequestKind.Deeplink` to `UrlLink` carrying the raw URL, change the pipe tag to `"URL"`, and have `MainWindow.HandleActivationRequest` hand `UrlLink` payloads to the router; verify `ActivationRequestQueueTests` still pass and add an encode/decode round-trip test for the pipe line
- [x] 3.2 Add the UI-free `UrlLinkGate` (FIFO, `busy` flag across the whole flow, `canRun` predicate, `Drain`) and wire it into `MainWindow` (offer on arrival, drain from `ShowModal`'s `finally` via `Dispatcher.BeginInvoke`); verify with `UrlLinkGateTests`: runs immediately when idle, holds while a modal is open, runs queued links strictly in order one at a time, a throwing handler does not wedge the gate

## 4. Error dialog

- [x] 4.1 Add `UrlLinkErrorWindow` (reason text, optional example with "Copy example" button, dark title bar like the other dialogs) and route every `Rejected` result and every fetch/parse failure of a link action through it, including `open-session-log`; verify manually in a Debug instance with `multiclod://sessions/start/batch` (missing `uri`), a `.csv` source, an unknown action, and a malformed `open-session-log` link, confirming the example is on the clipboard after clicking the button

## 5. Start-batch flow

- [x] 5.1 Add `StartBatchConfirmWindow` with the source line, non-https warning line, and project `ComboBox` + "New project..." name field using `ValidateProjectName`; extract the preselection/warning rules into a small pure class and verify with unit tests for: matching `project=` (case-insensitive), unknown `project=` -> New with name prefilled, no `project=` -> selected project or Uncategorized, https/http/UNC/local warning text, empty and duplicate new-project names disable OK
- [x] 5.2 Add `preloadWorkbookPath` to `BatchStartWindow` (loaded via the existing `LoadWorkbookAsync` in `Loaded`) and refactor `MainWindow.OnBatchStart` into `RunBatchStart(resolveParent, preloadPath)` so the right-click path is unchanged and a new-project parent is created only after `ShowModal(dialog) == true`; verify the existing `BatchStart*` tests still pass and manually that a right-click Batch Start behaves exactly as before
- [x] 5.3 Implement the `sessions/start/batch` handler: confirm -> `DeeplinkSourceFetcher` into `DeeplinkImportStorage` with `DeeplinkProgressWindow` -> `PK` signature check with the "behind a sign-in?" message -> `RunBatchStart`; verify end to end in a throwaway Debug instance with a local `.xlsx` (confirm shows warning, grid pre-filled, sessions not started until Start Sessions), cancel at confirm (nothing fetched), new project + close window (no project created), new project + Start Sessions (project created and holds sessions), and an https URL served by a local test server

## 6. Docs

- [x] 6.1 Write `docs/url-protocols.md` covering both schemes and registration, the routing rule, `open-session-log` (`url`) and `sessions/start/batch` (`uri`, `project`) with encoded examples, confirm/warning/error behavior, queuing, the temp-file cleanup, Debug/Release shared registration, and the untrusted-input note; replace `README.md`'s deeplink section with a pointer, add one sentence and the link to `CLAUDE.md`'s feature overview, and verify every example URL in the doc round-trips through `UrlLinkRouter.Parse` (a test that reads the doc's example block, or a manual check noted in the PR description)
