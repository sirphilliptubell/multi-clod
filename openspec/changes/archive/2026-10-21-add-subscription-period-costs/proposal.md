# Proposal

## Why

People on a Claude subscription (e.g. a $100 plan) only see API-rate cost estimates in multi-clod, with no way to relate them to a billing period. Showing spend since the subscription's monthly start date, broken down by model family, lets them judge how much of their plan they are using.

## What Changes

- New Settings option (off by default): "Subscription start date" - a toggle plus a day-of-month (1-31) picker.
- New text in the main window title bar, shown only while the option is on (and "Show estimated costs" is on). It reads like `Since Oct 14 · Total $145.79 · Opus $123.45 · Sonnet $22.34`.
- It totals cost for all started sessions since the most recent occurrence of that day-of-month (local midnight), grouped by model family (Opus, Sonnet, Haiku, ...), version dropped, zero-cost families omitted, highest spend first. On the next occurrence of that day it resets to the new period.
- The per-file cost cache gains time-bucketed costs so a period total can be computed without re-reading transcripts on every launch.

## Capabilities

### New Capabilities
- `subscription-period-costs`: configuring a subscription start day and displaying period-to-date cost, in total and by model family, in a title-bar text.

### Modified Capabilities

(none - `openspec/specs/` has no existing capabilities)

## Impact

- `Persistence\AppSettings` (two new fields), `Settings\SettingsView` (new controls + event), `MainWindow.xaml(.cs)` (new top row, wiring).
- `Costs\` : `SessionCostCacheFile`, `SessionCostFileProcessor`, `SessionCostMonitorService`, `SessionCostAggregator` plus a new period aggregator and model-family helper; existing sidecars are reparsed once.
- Tests in `tests\MultiClod.App.Tests`.
- Only sessions registered in multi-clod are counted; Claude Code usage elsewhere is not.
