# Proposal

## Why

Any web page can present a `multi-clod://` link, and Multi-Clod fetches whatever it points to without asking. A link to an attacker's network share (`\\host\...`) can make Windows send the user's sign-in hash to that host. Separately, Debug and Release builds share one link registration, so running a Debug build takes real links away from the installed copy.

## What Changes

- **BREAKING**: Every deeplink asks the user whether they trust it before anything is fetched, unless its server is on their trusted list. Previously the fetch started immediately.
- The Multi-Clod settings page gets a list of trusted servers for `\\`, `http://` and `https://` sources. It starts empty.
- The prompt has an "Always trust this server" checkbox, off by default, that adds the server to that list.
- A download that redirects to a different server asks again, unless that server is trusted too.
- Links to local files always ask, since they have no server to trust.
- Repeated clicks on a link that is already waiting or downloading no longer start a second import.
- Debug builds register and accept `multi-clod-debug://` only. Release builds keep `multi-clod://`.

Out of scope: wildcard or per-folder trust, and confirming the Explorer "Multi-Clod from here" command.

## Capabilities

### New Capabilities
- `deeplink-imports`: how Multi-Clod receives links to shared session logs, decides whether the source is trusted, and which link scheme each build owns.

### Modified Capabilities

None. The new setting is an addition to the Multi-Clod page and changes no requirement in `settings-pages`.

## Impact

- `src/MultiClod.App/Deeplink/`: scheme constant, installer, source parsing, fetcher redirects, and a new trust prompt.
- `MainWindow.xaml.cs`: deeplink request handling and settings wiring.
- `Persistence/AppSettings.cs` and `Settings/SettingsView`: the trusted server list.
- `README.md` and `CLAUDE.md`: deeplink, settings and Debug build documentation.
- No new dependencies. Existing `multi-clod://` links keep working in Release builds.
