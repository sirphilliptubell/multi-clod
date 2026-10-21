# Design

## Context

Costs are computed per JSONL log file by `SessionCostFileProcessor`, which keeps an incremental sidecar (`SessionCostCacheFile`) holding only `ModelCostsUsd` (model slug -> total, null when unpriced). `SessionCostMonitorService` watches every started session and feeds one `SessionCostSummary` per session node. No timestamps survive into the cache, so a "since date" total cannot be derived from it today. `ClaudeUsageReader` already yields each line's timestamp. The main window has no top bar: column 0 is the rail, column 1 the panel, column 3 the canvas.

## Goals / Non-Goals

**Goals:**
- Period-to-date total and per-family breakdown, live-updating, cheap on launch (no full reparse after first migration).
- Reuse the existing watch/aggregate pipeline rather than a second scanner.

**Non-Goals:**
- Counting Claude Code usage from outside multi-clod, or sessions that have been deleted from the tree.
- Modelling plan limits, quotas, or Anthropic's real billing anchor time/timezone.
- Changing existing per-session badges or breakdown tooltips.

## Decisions

1. **Time buckets in the sidecar.** Add `PeriodCostsUsd`: `Dictionary<DateTime bucketStartUtc, Dictionary<string slug, decimal?>>` with 15-minute buckets, written alongside `ModelCostsUsd` by the same `ProcessLine`. 15 minutes (not hourly/daily) because every real timezone offset is a multiple of 15, so local-midnight period starts always land on a bucket boundary and totals are exact. Lines with no timestamp are skipped for period totals (they still count in `ModelCostsUsd`). *Alternative:* daily UTC buckets - simpler but wrong near the boundary for non-UTC users. *Alternative:* re-scan files on demand - slow for large transcripts.
2. **Sidecar migration.** A sidecar with `PeriodCostsUsd == null` is treated like the existing "needs full reparse" cases (`startOffset = 0`), so legacy caches are rebuilt once. The existing self-heal path is unchanged and also rebuilds buckets.
3. **Aggregation in a new `SubscriptionPeriodCostTracker`.** `SessionCostMonitorService.WatchedSession.ProcessFileChanged` already holds the latest per-file result on the drain thread; it additionally publishes `(filePath -> buckets)` to the service, which keeps one dictionary across all sessions (cleared per-session on `ClaudeSessionId` change and on unregister). Alternative of summing the per-session summaries was rejected because summaries carry no time data.
4. **Period start as a pure function.** `SubscriptionPeriod.StartFor(DateOnly today, int day)` returns the clamped most-recent occurrence; the tracker converts local midnight to UTC and sums buckets >= start. Pure, so it is unit-testable and DST-safe (conversion done per call).
5. **Model family helper.** `ModelFamily.FromSlug` strips `claude-`, then returns the first segment that is not purely digits (dates and versions), title-cased: `claude-opus-4-8` -> Opus, `claude-3-5-haiku-20241022` -> Haiku, `claude-fable-5` -> Fable. A null (unpriced) slug cost is excluded; empty slugs are ignored. Unrecognized shapes fall back to the first segment.
6. **Refresh.** Tracker recomputes and raises a change event (dispatched to the UI) whenever buckets change or the setting changes, and on the monitor's existing 30s-class backstop tick so midnight rollover is picked up without a new timer. Strip text is built by a small formatter reusing `CostFormatting.FormatKnownAmount`.
7. **UI.** The text is appended to the window title (`MainWindow.UpdateWindowTitle`, alongside the update-status suffix) from a new singleton `SubscriptionPeriodDisplaySettings` (enabled flag + text), combining with `CostDisplaySettings.ShowCosts`, following that class's pattern. Settings gets a toggle and a `ComboBox` of 1-31 under the existing cost toggle, enabled only while the toggle is on, with a new `SubscriptionPeriodChanged` event persisted in `AppSettings` (`SubscriptionPeriodEnabled`, `SubscriptionStartDay`, default off / 1).
8. **Date semantics.** The user said "pick a date", e.g. "the 14th". Stored as a day-of-month, not a full date, since the period repeats monthly.

## Risks / Trade-offs

- Sidecar growth (one entry per active 15-min bucket per model) -> negligible versus transcript size; buckets older than any plausible period are not pruned in this change.
- Deleting a session removes its spend from the total -> documented non-goal; the figure is an estimate.
- First launch after upgrade reparses all transcripts -> one-time cost, same mechanism as the existing self-heal.
- Local midnight is not Anthropic's real reset moment -> accepted approximation, noted in the setting's description.
- Unpriced models contribute nothing -> consistent with "exclude $0" request; per-session badges still show the `>` hedge.
