# deeplink-imports Specification

## Purpose

Lets users open shared session logs from a link while keeping them in control of which servers and files Multi-Clod contacts on the link's behalf.

## Requirements

### Requirement: Separate link scheme per build
Release builds SHALL register and accept only `multi-clod://` links. Debug builds SHALL register and accept only `multi-clod-debug://` links.

#### Scenario: Debug build runs beside an installed copy
- **WHEN** a Debug build starts on a machine where the installed Release copy has registered `multi-clod://`
- **THEN** `multi-clod-debug://` links open the Debug build and `multi-clod://` links still open the installed copy

#### Scenario: Link for the other build
- **WHEN** a Debug build is started with a `multi-clod://` link
- **THEN** it does not prompt for or fetch the link's source

### Requirement: Trust prompt before access
Multi-Clod SHALL ask the user whether they trust a deeplink before it contacts the source's server or reads the source file, unless the server is trusted.

#### Scenario: User accepts
- **WHEN** a link to an untrusted server arrives and the user chooses to open it without ticking "Always trust this server"
- **THEN** the session log is fetched and shown, and the trusted server list is unchanged

#### Scenario: User declines
- **WHEN** the user cancels, closes the prompt or presses Escape
- **THEN** nothing is contacted or read, and no viewer or error is shown

#### Scenario: Enter pressed as the prompt appears
- **WHEN** the prompt opens and the user presses Enter without moving focus
- **THEN** the link is declined

#### Scenario: Local file
- **WHEN** a link points to a local path such as `C:\logs\session.zip`
- **THEN** the user is asked every time, whatever the trusted list contains

#### Scenario: Log is already open
- **WHEN** a link arrives whose source already has a viewer window open
- **THEN** that window is focused without a prompt

### Requirement: Always trust from the prompt
The trust prompt SHALL offer an "Always trust this server" checkbox for web and network share sources, unticked each time it opens. Accepting with it ticked SHALL add the named server to the trusted list.

#### Scenario: Accepting with the box ticked
- **WHEN** the user ticks the box and opens the link
- **THEN** the log is fetched, the server appears in the settings list, and later links to it do not prompt

#### Scenario: Declining with the box ticked
- **WHEN** the user ticks the box and then declines
- **THEN** the trusted server list is unchanged

#### Scenario: Local file
- **WHEN** the prompt is for a local file
- **THEN** the checkbox is not shown

#### Scenario: Redirect prompt
- **WHEN** the user accepts a redirect with the box ticked
- **THEN** the redirect's server is added, not the server that redirected to it

### Requirement: Prompt identifies the source
The trust prompt SHALL show the full source and, separately, the server that would be contacted. International host names SHALL be shown in their ASCII form.

#### Scenario: Misleading address
- **WHEN** the source is `https://example.com@evil.test/session.zip`
- **THEN** the prompt names `https://evil.test` as the server

#### Scenario: Look-alike host name
- **WHEN** the host name contains non-ASCII characters
- **THEN** the prompt shows the server in its `xn--` form

#### Scenario: Network share
- **WHEN** the source is a `\\server\share` path
- **THEN** the prompt warns that Windows may send the user's sign-in details to that server

#### Scenario: Very long source
- **WHEN** the source is too long to fit in the prompt
- **THEN** the server and the prompt's buttons remain visible and the full source can still be read

### Requirement: Trusted sources skip the prompt
Multi-Clod SHALL fetch without prompting when the source's server is on the trusted list. A match SHALL require the same type (`\\`, `http://` or `https://`), the same host ignoring case, and for web addresses the same port.

#### Scenario: Trusted server
- **WHEN** `https://logs.example.com` is trusted and a link to `https://LOGS.example.com/a/session.zip` arrives
- **THEN** the session log is fetched without a prompt

#### Scenario: Trusted network server
- **WHEN** `\\fileserver` is trusted and a link to `\\FILESERVER\logs\session.zip` arrives
- **THEN** the session log is fetched without a prompt

#### Scenario: Different type
- **WHEN** only `https://logs.example.com` is trusted and a link to `http://logs.example.com/session.zip` arrives
- **THEN** the user is prompted

#### Scenario: Different port
- **WHEN** only `https://logs.example.com` is trusted and a link to `https://logs.example.com:8443/session.zip` arrives
- **THEN** the user is prompted

#### Scenario: Subdomain or similar name
- **WHEN** only `https://example.com` is trusted and a link to `https://logs.example.com/session.zip` or `https://example.com.evil.test/session.zip` arrives
- **THEN** the user is prompted

### Requirement: Redirects are checked
When a web download redirects to a different server, Multi-Clod SHALL apply the same trust check to that server before contacting it. It SHALL refuse a redirect from `https://` to `http://` or to anything that is not a web address.

#### Scenario: Redirect to an untrusted server
- **WHEN** a trusted server redirects to a server that is not trusted
- **THEN** the user is asked about the new server before it is contacted

#### Scenario: Redirect declined
- **WHEN** the user declines the redirect
- **THEN** the import stops with no viewer or error, and no partial import is left behind

#### Scenario: Redirect on the same server
- **WHEN** a server the user has accepted for this import redirects to another address on the same server
- **THEN** the download continues without another prompt

#### Scenario: Insecure redirect
- **WHEN** an `https://` download redirects to an `http://` address
- **THEN** the import fails with an error that explains why

### Requirement: Unsupported sources are refused
Multi-Clod SHALL refuse a source that is not a web address, a `\\server\share` path or a full local path. It SHALL show an error without accessing the source.

#### Scenario: Device path
- **WHEN** the source starts with `\\?\` or `\\.\`
- **THEN** an error is shown and nothing is accessed

#### Scenario: Other scheme or relative path
- **WHEN** the source is `ftp://example.com/a.zip` or `logs\session.zip`
- **THEN** an error is shown and nothing is accessed

### Requirement: One import per source at a time
Multi-Clod SHALL ignore a link whose source is already waiting for an answer or being imported. It SHALL show at most one trust prompt at a time, in the order the links arrived.

#### Scenario: Link clicked twice
- **WHEN** the same link is clicked again while its prompt or download is in progress
- **THEN** only one import runs and one viewer opens

#### Scenario: Different links in quick succession
- **WHEN** a second link arrives while the first one's prompt is open
- **THEN** the second prompt appears after the first is answered

### Requirement: Manage trusted servers
The Multi-Clod settings page SHALL let the user view, add and remove trusted servers. The list SHALL start empty, be saved between runs, and take effect from the next link.

#### Scenario: Adding a server
- **WHEN** the user adds `https://logs.example.com`
- **THEN** it appears in the list, is still there after a restart, and links to it no longer prompt

#### Scenario: Pasting a full address
- **WHEN** the user adds `https://logs.example.com/a/session.zip` or `\\fileserver\logs`
- **THEN** only the server part, `https://logs.example.com` or `\\fileserver`, is added and shown

#### Scenario: Invalid entry
- **WHEN** the user tries to add `logs.example.com`, a local path or `*.example.com`
- **THEN** nothing is added, their text is kept, and a message explains the accepted forms

#### Scenario: Duplicate entry
- **WHEN** the user adds a server that is already listed, in any letter case
- **THEN** the list still contains it once

#### Scenario: Removing a server
- **WHEN** the user removes a server
- **THEN** the next link to it prompts

#### Scenario: Unreadable entry in the saved list
- **WHEN** the saved list contains an entry that is not a valid server
- **THEN** that entry trusts nothing and the other entries still work
