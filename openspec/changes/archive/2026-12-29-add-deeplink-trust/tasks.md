# Tasks

## 1. Debug link scheme

- [x] 1.1 Make `DeeplinkProtocol.UriScheme` and the installer's display text differ in Debug (design decision 1), and build the links in `DeeplinkUriTests` from the constant; verify with tests that the current build's scheme parses and the other build's scheme is rejected
- [x] 1.2 Correct the comments that describe a shared registration, and document `multi-clod-debug://` in `CLAUDE.md`'s Debug vs Release section and `README.md`; verify that no text still says the builds share a scheme
- [x] 1.3 Verify that a Debug run creates `HKCU\Software\Classes\multi-clod-debug` and leaves `multi-clod` unchanged, and that a Release build compiles with `multi-clod` as its scheme

## 2. Source and trust rules

- [x] 2.1 Add `TrustedServer` parsing and matching (design decision 3); verify with tests for case, default and custom ports, user info, international names, longer addresses, subdomains, similar names, and rejected entries (no scheme, local path, wildcard)
- [x] 2.2 Add `DeeplinkSource` parsing (design decision 2); verify with tests for each kind, `//server/share`, `..` segments, device prefixes in both slash styles, relative paths and other schemes, and that parsing never accesses the file system
- [x] 2.3 Switch `DeeplinkSourceKey` and `DeeplinkImportCoordinator` to `DeeplinkSource`; verify that their existing tests pass after being adapted

## 3. Redirects

- [x] 3.1 Follow redirects manually with an approval callback (design decision 5); verify with a fake message handler that same-server redirects continue, a new server is not contacted before approval, a server approved earlier isn't asked about again, `https` to `http` and non-web targets fail, and an endless redirect stops
- [x] 3.2 Handle a declined redirect as a distinct outcome; verify with a test that no completion marker, zip or extracted content remains and that a later attempt fetches again

## 4. Trusted server settings

- [x] 4.1 Add `TrustedDeeplinkServers` to `AppSettings` (design decision 4); verify with tests for a missing file, an older file without the key, a round trip, `null`, and an invalid entry beside a valid one
- [x] 4.2 Add a "Deeplinks" section to `SettingsView` with the list, Add and Remove, validation message and scope text, saved through `MainWindow`; verify in the running app the "Manage trusted servers" scenarios, in all three themes
- [x] 4.3 Describe the setting in `README.md` and in `CLAUDE.md`'s settings summary; verify them against the running app

## 5. Trust prompt

- [x] 5.1 Add `DeeplinkRequestQueue` (design decision 7); verify with tests that repeats are dropped while pending or importing, a source can be opened again after it ends or fails, and prompts are shown one at a time in order
- [x] 5.2 Add `DeeplinkTrustDialog` (design decision 6); verify in the running app that Enter and Escape decline, a very long source keeps the buttons visible, the network share warning appears, the "Always trust this server" checkbox starts unticked and is hidden for local files, and it is legible in all three themes
- [x] 5.3 Connect the queue, trust check, dialog and redirect approval in `MainWindow`, and make `ShowModal` restore the previous value; verify in the running app with a link that starts the app, a link while it is running, and a link while another dialog is open, and that accepting with the checkbox ticked adds the server to the settings list and stops later prompts while declining does not
- [x] 5.4 Replace the README warning that downloads start without confirmation, and update its "Data and privacy" text; verify them against the running app

## 6. Integration

- [x] 6.1 Build and run the full test suite with the commands in `CLAUDE.md`; verify that all tests pass
- [x] 6.2 Walk through the spec's scenarios in a Debug build with a scratch `MULTICLOD_DATA_DIR`, using `multi-clod-debug://` links to a local web server; verify from the server's log that nothing is requested before approval

## Workflow follow-up

- Archive the change once it is implemented and verified, syncing the specs.
