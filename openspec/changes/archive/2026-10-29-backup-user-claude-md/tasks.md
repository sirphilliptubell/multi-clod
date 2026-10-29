# Tasks

## 1. Setting

- [x] 1.1 Add `AppSettings.BackUpClaudeMd` (default true) and cover its default and round-trip persistence in `AppSettingsStoreTests`; verify the test passes
- [x] 1.2 Add the toggle to `SettingsView` (load, change handler, persist via `PersistSetting`) and verify manually in a Debug instance using `MULTICLOD_DATA_DIR` that it persists across a restart

## 2. Backup service

- [x] 2.1 Implement `ClaudeMdBackupService` scan logic in `Context/` (tree resolution, content hash, newest-backup lookup, duplicate skipping, atomic write, UTC naming, import subfolders, same-second suffix); verify with unit tests against a temp directory covering first backup, duplicate skip, changed content, empty content, missing file, import layout, same-named imports in different directories, and same-second collision
- [x] 2.2 Add watching: directory-level `FileSystemWatcher`s with ~1 s debounce, reconciling the watched set after each scan so new imports are picked up, and a full rescan on watcher error; verify with tests using a short debounce for edit, delete-and-recreate, truncation, and adding an `@import`
- [x] 2.3 Swallow and log IO errors (brief retry on locked files, missing directories); verify via a test that a locked file does not throw

## 3. Integration

- [x] 3.1 Create the service in `MainWindow`, start it on launch when the setting is on, and start/stop it when the toggle changes (toggling on scans immediately); verify in a Debug instance with scratch `MULTICLOD_DATA_DIR` and `CLAUDE_CONFIG_DIR` that startup, edit, truncate and repeat-save behave per the spec
- [x] 3.2 Update the project `CLAUDE.md` description to mention the backup setting and its location, and verify the text matches behavior
