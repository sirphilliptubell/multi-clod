# subscription-period-costs Specification

## Purpose

Lets users on a Claude subscription compare their usage against their billing period by showing estimated cost since their subscription's monthly start day, in total and by model family.

## Requirements

### Requirement: Subscription start day setting
The system SHALL provide a Settings option, off by default, that enables subscription-period costs and lets the user choose a day of the month from 1 to 31. The setting SHALL persist across launches.

#### Scenario: Default state
- **WHEN** the app runs with no previously saved settings
- **THEN** subscription-period costs are disabled and no period text is shown in the title bar

#### Scenario: Enabling the option
- **WHEN** the user turns the option on and picks day 14
- **THEN** the choice is persisted and the title-bar text appears without restarting the app

### Requirement: Period start resolution
The system SHALL treat the period as starting at local midnight of the most recent occurrence of the chosen day on or before today. If a month has fewer days than the chosen day, the last day of that month SHALL be used.

#### Scenario: Day already passed this month
- **WHEN** today is Oct 21 and the chosen day is 14
- **THEN** the period starts Oct 14 at 00:00 local time

#### Scenario: Day not yet reached this month
- **WHEN** today is Nov 10 and the chosen day is 14
- **THEN** the period starts Oct 14 at 00:00 local time

#### Scenario: Short month
- **WHEN** the chosen day is 31 and today is Mar 5, 2027
- **THEN** the period starts Feb 28, 2027 at 00:00 local time

### Requirement: Period title-bar text
While the option is on and "Show estimated costs" is on, the system SHALL append to the main window title bar text containing the period start date, the total period cost, and one entry per model family. The text SHALL be omitted otherwise.

#### Scenario: Title content
- **WHEN** the period start is Oct 14 and the period cost is $123.45 on Opus and $22.34 on Sonnet
- **THEN** the title bar shows "Since Oct 14", a total of $145.79, "Opus $123.45" and "Sonnet $22.34"

#### Scenario: Costs hidden
- **WHEN** the user turns off "Show estimated costs"
- **THEN** the title-bar text is omitted even if the subscription option is on

### Requirement: Model family grouping
The system SHALL group period cost by model family, derived from the model identifier with version numbers and snapshot dates ignored, so that different versions of one family (e.g. Opus 4.5 and Opus 4.8) are summed into a single entry. Families with a zero or unpriced cost SHALL be omitted. Entries SHALL be ordered highest cost first.

#### Scenario: Versions merged
- **WHEN** the period includes $10.00 on claude-opus-4-8 and $5.00 on claude-opus-4-5
- **THEN** the title bar shows a single "Opus $15.00" entry

#### Scenario: Ordering and omission
- **WHEN** Sonnet cost is $50.00, Opus is $20.00, and Haiku is $0.00
- **THEN** the title bar lists Sonnet first, then Opus, and does not list Haiku

### Requirement: Period reset
The system SHALL count only usage whose timestamp falls on or after the period start. When the current period changes, the displayed values SHALL reset to include only usage since the new start without requiring a restart.

#### Scenario: Usage before the period start
- **WHEN** a session logged $40.00 on Oct 13 and $3.00 on Oct 15 and the period starts Oct 14
- **THEN** the period total is $3.00

#### Scenario: Rollover
- **WHEN** the local date passes from Nov 13 to Nov 14 with chosen day 14 while the app is running
- **THEN** the title bar changes to "Since Nov 14" and shows only usage from Nov 14 onward

### Requirement: Period total is accurate across restarts
The period cost SHALL be the same after an app restart as it was before, including for sessions that were previously cached without time information.

#### Scenario: Legacy cache
- **WHEN** the app launches with cost caches written before this feature existed
- **THEN** those transcripts are re-read once and the period total includes their usage since the period start
