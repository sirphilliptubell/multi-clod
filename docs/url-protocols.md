# URL protocols

multi-clod can be driven by clicking a link. Windows routes the link to the app, which either
performs the action or explains, in a dialog, why it could not.

## Schemes

Two schemes are registered for the current user (`HKCU\Software\Classes\<scheme>`), and **every
action works on both**:

| Scheme        | Notes                                                        |
|---------------|--------------------------------------------------------------|
| `multi-clod://` | The original spelling.                                     |
| `multiclod://`  | Same behavior, no hyphen. Used by the examples the app generates. |

The registration points at the running app's own exe and is re-written on every launch, so it
survives updates. Debug and Release builds share one registration per scheme: whichever build
started most recently owns the links until the other one next starts.

If the app is already running the link is handed to that instance (it is restored and brought
forward). Otherwise the app starts and then handles the link.

## Routing

An action is identified by the link's **host and path**, never by its scheme:

```text
multiclod://sessions/start/batch?uri=...
          └─┬──────┘└────┬────┘
          host         path          -> action "sessions/start/batch"
```

Parameter values must be percent-encoded. A link that matches no action, or whose parameters are
invalid, is **never partly acted on**: the app comes to the foreground and shows a dialog with the
reason. When the action was recognized but its parameters were wrong the dialog also shows a
corrected example URL and a **Copy example** button.

## Actions

### `open-session-log`

Imports a shared Claude Code session transcript zip and opens it read-only in its own window.

| Parameter | Required | Meaning                                                               |
|-----------|----------|-----------------------------------------------------------------------|
| `url`     | yes      | The zip: an `http(s)` URL, a UNC path or a local path (percent-encoded). |

```url
multiclod://open-session-log?url=https%3A%2F%2Fexample.com%2Fsession.zip
```

The zip should contain one or more top-level `<sessionId>.jsonl` transcripts, each with an optional
`<sessionId>/subagents/*.jsonl` folder alongside it. Anything else in the zip shows up in a separate
"Other files" tab in the viewer. The import is entirely separate from the app's own session tree and
`~/.claude/projects` - nothing is written there.

Note this action's parameter is named `url`, while `sessions/start/batch` uses `uri`.

### `sessions/start/batch`

Downloads a Batch Start workbook and opens Batch Start with it already loaded - as if you had
right-clicked a project, chosen **Batch Start...** and browsed to the file.

| Parameter | Required | Meaning                                                                |
|-----------|----------|------------------------------------------------------------------------|
| `uri`     | yes      | The workbook: an `http(s)` URL, a `file://` URL, a UNC path or a local path (percent-encoded). Its **path must end in `.xlsx`** (case-insensitive; a `?query` or `#fragment` after it is ignored). |
| `project` | no       | A project name to start the batch in.                                  |

```url
multiclod://sessions/start/batch?uri=https%3A%2F%2Fexample.com%2Fplan.xlsx&project=MyProject
```

What happens, in order:

1. **Confirm.** One dialog shows the exact source, a warning line when it is not https (plain
   `http` is unencrypted; UNC/local paths are files, not downloads), and a project picker.
   **Nothing is fetched or read before you confirm.**
   - `project` matches an existing project (case-insensitive): it is preselected, and you can still
     change it.
   - `project` names no existing project: the picker starts on **New project...** with that name
     filled in.
   - No `project`: the project selected in the tree is preselected, or Uncategorized.
2. **Download.** http(s) sources are fetched **anonymously** (no credentials; a source that needs
   you to sign in fails with a clear message), UNC/local sources are copied. Sources larger than the
   same limit `open-session-log` uses are refused. The file is kept under
   `~/.multi-clod/deeplink-imports/` and cleared on the next app launch.
3. **Batch Start opens** under the chosen project with the workbook loaded and validated exactly as
   if browsed. **No session starts until you click Start Sessions.**
4. A **new** project is created only when Start Sessions succeeds. Cancelling, a failed download or
   an invalid workbook leaves the tree untouched.

Links that arrive while a dialog is open (or before the window exists) wait and are handled one at
a time, in the order received, once no dialog is open.

## Errors

| Situation                                              | What you see                                   |
|--------------------------------------------------------|------------------------------------------------|
| Unknown action                                         | Reason plus the list of supported actions.     |
| Missing/empty/duplicate parameter, source not `.xlsx`  | Reason plus a corrected, copyable example URL. |
| Download failed, too large, or not an Excel workbook   | Reason (for an HTTP error, the status).        |
| Workbook headers don't match the template              | Batch Start's usual header error.              |

## Security

Link contents are **untrusted input** - anyone can put a link in a message or web page. The
protections are: nothing is fetched before you confirm; the confirm dialog shows the exact source
and warns on non-https; only `.xlsx` is accepted; and the Batch Start grid shows every row,
including each row's directory and prompt, before you click Start Sessions. Only confirm links from
sources you trust, and read the grid before starting.
