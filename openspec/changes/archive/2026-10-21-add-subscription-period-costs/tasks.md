# Tasks

## 1. Period and family logic

- [x] 1.1 Add `SubscriptionPeriod.StartFor(today, day)` (clamped most-recent occurrence) with tests covering passed/not-yet-reached day, day 31 in a short month, and year rollover; verify `dotnet test` passes
- [x] 1.2 Add `ModelFamily.FromSlug` with tests for `claude-opus-4-8`, `claude-opus-4-5-20251101`, `claude-3-5-haiku-20241022`, `claude-sonnet-5`, `claude-fable-5`; verify tests pass

## 2. Time-bucketed cost cache

- [x] 2.1 Add 15-minute `PeriodCostsUsd` buckets to `SessionCostCacheFile` and populate them in `SessionCostFileProcessor.ProcessLine`, forcing a full reparse when a sidecar lacks them; extend `SessionCostFileProcessorTests` to verify bucket sums, timestamp-less lines being skipped, incremental append, and legacy-sidecar migration

## 3. Period aggregation

- [x] 3.1 Add `SubscriptionPeriodCostTracker` that merges per-file buckets across sessions, sums those at/after the period start, groups by family, drops zero/unpriced, and orders highest first; unit test the Opus-versions-merge and ordering/omission scenarios
- [x] 3.2 Add the strip-text formatter (`Since Oct 14 · Total $145.79 · Opus $123.45 · Sonnet $22.34`) with tests for the empty-period case and `<$0.01` handling
- [x] 3.3 Publish buckets from `SessionCostMonitorService` (clear on session id change/unregister, recompute on the backstop tick for rollover); verify via a test with a fake clock that crossing the start day resets totals

## 4. Settings and UI

- [x] 4.1 Add `SubscriptionPeriodEnabled` (default false) and `SubscriptionStartDay` (default 1) to `AppSettings`; verify they round-trip through the settings store
- [x] 4.2 Add the toggle + day ComboBox to `SettingsView` (day disabled while off, description notes local-midnight approximation) and a `SubscriptionPeriodChanged` event wired to persistence in `MainWindow`; verify manually that the choice survives restart
- [x] 4.3 Show the period text in the main window title bar (via a `SubscriptionPeriodDisplaySettings` singleton), omitted unless the option and "Show estimated costs" are both on; verify in a Debug instance (with `MULTICLOD_DATA_DIR` set) that it appears/hides live and updates as a session runs
- [x] 4.4 Update `CLAUDE.md`/`README.md` Settings description to mention the subscription period option; verify the text matches shipped behavior
