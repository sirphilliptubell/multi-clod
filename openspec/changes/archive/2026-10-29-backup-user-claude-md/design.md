# Design

## Context

The resolved user-level file is `ClaudeConfigDirectory.ClaudeMdPath`; `ContextTreeBuilder.BuildRoot` already resolves its recursive `@import` tree (with missing/cycle states). The Context tree currently has no file watching and rebuilds only after an in-app save, so changes made by other programs - the case this feature exists for - are not observed anywhere today. Settings live in `AppSettings` (immutable, persisted via `AppSettingsStore`, surfaced in `SettingsView`). `MultiClodDataDirectory.Root` is the data root and honors `MULTICLOD_DATA_DIR`. See proposal.md for motivation.

## Goals / Non-Goals

**Goals:**
- Catch every external modification of the top-level file and its imports while the app runs.
- Backups are cheap, append-only, and never throw into the UI.

**Non-Goals:**
- Recovering versions created and destroyed while the app was closed (only the on-start backup of whatever is on disk then is taken).
- Restore UI, retention, project-level files.

## Decisions

- **`ClaudeMdBackupService` in `Context/`**, a plain class taking the root path, backup root and a clock, so tests can drive it against temp directories. `MainWindow` owns one instance and calls start/stop from the setting (initial load and toggle changes). Hooking the tree rebuild instead was rejected: it only fires on in-app saves.
- **Watching:** one `FileSystemWatcher` per distinct parent directory of the files in the tree, filtered to those file names, plus a debounce (~1 s, restarted on each event) before a scan. Watching the directory rather than the file survives delete-and-recreate and atomic-rename saves, which editors and sync tools commonly use. After each scan the tree is re-resolved with `ContextTreeBuilder` and the watcher set is reconciled, so newly added imports get watched.
- **Scan:** for each existing file in the tree, read bytes (retry briefly on sharing violations), hash the content (SHA-256), compare with the hash of that file's newest backup, and write only when different. The newest backup is the greatest by (timestamp, collision sequence) parsed from the file name - plain string order would put a `-2` suffix before the unsuffixed name. The newest backup is re-read from disk each scan (files are tiny), which makes restart-with-no-edits a no-op.
- **Layout:** `backups/claude.md/claude.{yyyyMMddTHHmmssZ}.md` for the root; imports at `backups/claude.md/imports/{file-stem}-{first 8 hex of SHA-256 of the lowercased full path}/{file-stem}.{timestamp}.md`. The path hash keeps same-named imports from different directories apart. On a same-second collision with different content, append a numeric suffix before `.md` (e.g. `-2`); never overwrite.
- **Atomic writes:** write to a temp name in the destination folder, then move into place, so a crash cannot leave a half-written "latest" backup that would later be mistaken for the truth.
- **Setting:** `AppSettings.BackUpClaudeMd { get; init; } = true`, persisted like the other toggles; turning it on triggers an immediate scan, turning it off stops the watchers.
- **Errors** (locked file, missing dir, IO failure) are logged to the existing debug log and swallowed; the next change event retries naturally.

## Risks / Trade-offs

- [Tools rewriting the file repeatedly create many versions] → Content-hash dedup bounds growth to distinct contents.
- [A truncation becomes the "newest" backup] → Older backups are never pruned, so the last good copy stays available.
- [Unbounded disk growth] → Accepted: the files are small; add a retention setting later if it matters.
- [FileSystemWatcher can drop events, e.g. buffer overflow or network drives] → The watcher `Error` event triggers a full rescan.
- [Imports can point anywhere on disk] → Only files already shown in the Context tree are copied, into the user's own data directory.
