# Design

## Context

See proposal.md for motivation. Relevant current state:

- `DeeplinkProtocol.UriScheme` is one constant used by both `DeeplinkInstaller` and `DeeplinkUri`.
- `MainWindow.HandleDeeplinkRequest` runs on the UI thread, focuses an existing viewer, and otherwise calls `DeeplinkImportCoordinator.ImportAsync` immediately. A window is registered only once its import finishes, so two quick clicks import into the same folder at once.
- `ActivationRequestQueue.Attach`, called while `MainWindow` loads, delivers a startup link synchronously.
- `DeeplinkSourceFetcher` treats anything that isn't `http(s)` as a file path, and its `HttpClient` follows redirects automatically.
- `SettingsView` raises one event per setting, which `MainWindow` saves through `AppSettingsStore`.

## Goals / Non-Goals

**Goals:**
- The address that is checked is exactly the address that is fetched.
- Keep parsing and trust decisions free of WPF so they can be unit tested.
- Fail towards asking: missing, corrupt or unknown data never grants trust.

**Non-Goals:**
- Judging whether the content of a zip is safe. `SafeZipExtractor` keeps its existing limits.
- Defending against programs already running as the user, which can edit `settings.json`.

## Decisions

### 1. Choose the scheme with `#if DEBUG` in `DeeplinkProtocol`

This matches how `FromHereProtocol` separates the builds, and the installer and parser both follow from the one constant. The Debug registration's display text also says "(Debug)". Tests build their links from the constant.

*Alternative:* let Debug accept both schemes. Rejected because it would never be sent `multi-clod://` links once it stops registering them.

### 2. Parse once into a `DeeplinkSource`

Add a type with a kind (web, network share, local file), the canonical address, and a `TrustedServer` for the first two. The prompt, trust check, fetcher and `DeeplinkSourceKey` all use it, so no later step can interpret the raw text differently.

- Web: take the server from the parsed `Uri` (scheme, `IdnHost`, port), never from the text. This handles user info, letter case and default ports.
- Paths: reject device prefixes in either slash style, require a fully qualified path, then canonicalize with `Path.GetFullPath` before reading the server name. `//server/share` is therefore a network share. Reject server or share names of `.` or `..`.
- Parsing is purely textual. `File.Exists` or similar must not run before approval, because on a network path that already contacts the server.

A server name with a WebDAV suffix, such as `\\host@SSL@443`, is a different server from `\\host`.

A mapped drive such as `Z:\` counts as a local file and always prompts.

### 3. `TrustedServer` is an exact match on type, host and port

Its text form, such as `https://host:8443` or `\\host`, is what the settings page shows and `settings.json` stores. The same parser handles typed entries and saved ones, and reduces a longer address to its server.

Type is part of the match because an `http://` response can be altered in transit, so trusting `https://` must not imply it. Wildcards were rejected: they are easy to make too broad, and the list can hold several servers.

### 4. Store as a string list in `AppSettings`

Add `TrustedDeeplinkServers`, empty by default. Entries that don't parse are ignored when matching, but kept in the file and shown in the list so the user can remove them. Treat an explicit `null` as empty. The check reads the current in-memory settings when each link is handled.

### 5. Follow redirects manually

Turn off automatic redirects and loop, with a limit of 10. Each hop goes through an approval callback supplied by the caller. A server approved earlier in the same import isn't asked about again. Accept an `HttpMessageHandler` for tests.

Asking was chosen over blocking because common hosts redirect downloads to a separate storage domain, such as GitHub release files. Automatic following was rejected because an open redirect on a trusted server would bypass the list.

A declined redirect ends the import through a distinct outcome, not `DeeplinkImportException`, so the caller can close the progress window without an error.

### 6. A dedicated prompt that defaults to declining

Add `DeeplinkTrustDialog`, themed like the other dialogs. It shows the server prominently, and the full source in a read-only, scrolling text box. "Cancel" is the default and cancel button and has initial focus, because the window comes to the front unasked and may receive keys meant for another program.

An "Always trust this server" checkbox grants permanent trust to the exact `TrustedServer` shown. It is never pre-ticked and is hidden for local files. Its server is added through the same code path as the settings page, which is refreshed if it is showing. Links already waiting are checked again when their turn comes, so they benefit from it at once.

### 7. Serialize links in `MainWindow`

Move the flow into a small WPF-free `DeeplinkRequestQueue`. It tracks source keys from arrival until the import ends, drops repeats, and allows one prompt at a time. Downloads may still overlap for different sources. Redirect prompts use the same one-at-a-time gate.

Post the prompt through the dispatcher at a low priority instead of showing it inside `HandleActivationRequest`. Otherwise a link that starts the app would block `MainWindow` while it is still loading.

The prompt goes through `ShowModal`, which must now restore the previous `isModalDialogOpen` value rather than set it to false, because a link can arrive while another dialog is open.

## Risks / Trade-offs

- [Trusting a shared host such as `https://github.com` trusts everyone's files there] → The settings text says that trust covers everything on the server. Extraction limits and the read-only viewer still apply.
- [A habitual tick makes trust permanent] → The box starts unticked, only takes effect on accepting, and the server can be removed in Settings.
- [Approving a network share still lets Windows send sign-in details] → The prompt says so. It can't be prevented without impersonation, which is out of proportion here.
- [A web page can trigger many links and so many prompts] → One prompt at a time and repeats dropped. Browsers also ask before opening an external app.
- [A `multi-clod://` registration written by an older Debug build still points at it] → The Release copy overwrites it on its next start. Until then such a link only opens the Debug window.
- [`#if DEBUG` leaves the Release scheme outside the test run] → The Release value is unchanged, and a task checks it in a Release build.

## Migration Plan

No data migration. Existing settings files load with an empty list, so links that used to open directly will prompt. Rolling back is safe: older versions ignore the new key, although they drop it the next time they save.
