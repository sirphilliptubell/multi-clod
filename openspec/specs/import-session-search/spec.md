# import-session-search Specification

## Purpose

Lets the user find past Claude Code session transcripts to import by searching their content, with plain words and exact quoted phrases.

## Requirements

### Requirement: All terms must match
The system SHALL return a transcript only if every search term appears in its content, in any order and on any lines, compared case-insensitively. Words outside double quotes SHALL each be a separate term.

#### Scenario: Words on different lines
- **WHEN** the user searches `alpha charlie` and a transcript contains "alpha" on one line and "charlie" on another
- **THEN** that transcript is returned

#### Scenario: One word missing
- **WHEN** the user searches `alpha delta` and a transcript contains "alpha" but not "delta"
- **THEN** that transcript is not returned

### Requirement: Quoted phrases match whole and untrimmed
The system SHALL treat text enclosed in a pair of double quotes as one term that must appear verbatim, including any leading or trailing spaces inside the quotes, compared case-insensitively.

#### Scenario: Trailing space distinguishes words
- **WHEN** the user searches `"the cat " "in the" hat` and one transcript contains "the cat in the hat" and another contains "the catalog in the hat"
- **THEN** only the first transcript is returned

#### Scenario: Phrase words must be adjacent
- **WHEN** the user searches `"cat in"` and a transcript contains "the cat sat in the hat"
- **THEN** that transcript is not returned

### Requirement: Malformed quotes degrade gracefully
The system SHALL ignore an unclosed double quote, treating the text after it as ordinary words, and SHALL drop an empty quoted pair. Duplicate terms SHALL be collapsed.

#### Scenario: Unclosed quote
- **WHEN** the user searches `"unclosed word`
- **THEN** the terms are the plain words "unclosed" and "word"

#### Scenario: Empty quotes
- **WHEN** the user searches `hat ""`
- **THEN** the only term is "hat"

#### Scenario: Query with no terms
- **WHEN** the query is empty, whitespace, or only empty quotes and the user starts a search
- **THEN** no search runs and the window shows a hint that mentions double quotes

### Requirement: Parsed terms are displayed when quotes are used
While the search box text contains at least one complete quoted phrase, the system SHALL show one chip per parsed term below the search box, updating as the user types. Quoted phrases SHALL be visually distinct from plain words, shown in a monospaced font with their quotes visible so inner spaces can be seen. With no quoted phrase, the chips SHALL be hidden.

#### Scenario: Mixed query
- **WHEN** the user types `"The cat " hat`
- **THEN** two chips appear: a distinct monospaced chip `"The cat "` and a plain chip `hat`

#### Scenario: Plain query
- **WHEN** the search box contains `the cat in the hat`
- **THEN** no chips are shown
