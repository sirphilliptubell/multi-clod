# Proposal

## Why

The Import Session window finds transcripts that contain every whitespace-separated word of the query. A multi-word query like `The cat in the hat` therefore matches any session containing those words anywhere, giving many false positives. Users need a way to require an exact phrase, including its surrounding spaces (e.g. "the cat " but not "catalog").

## What Changes

- The search query accepts double-quoted phrases. Text inside a pair of quotes is matched whole, verbatim and untrimmed, case-insensitively. Text outside quotes is still split into individual words.
- A session matches only if every term (phrase or word) appears somewhere in its transcript, as today.
- Malformed input degrades gracefully: an unclosed quote is ignored and an empty `""` is dropped.
- When the query contains at least one quoted phrase, a row of chips under the search box shows each parsed term, with phrases styled distinctly (monospace, quotes visible so inner spaces can be seen). With no quotes, the row stays hidden and the window looks as before.
- The empty-query hint mentions the quote syntax.

## Capabilities

### New Capabilities
- `import-session-search`: Searching past Claude Code session transcripts from the Import Session window - term syntax (words and quoted phrases), match semantics, and live display of the parsed terms.

### Modified Capabilities

(none - no existing spec covers Import search)

## Impact

- `src/MultiClod.App/Import/SearchTermParser.cs` (new), `Import/ClaudeSessionSearchService.cs`
- `src/MultiClod.App/ImportSessionWindow.xaml` / `.xaml.cs` (chip row, text-changed hook, hint text)
- `tests/MultiClod.App.Tests/ClaudeSessionSearchServiceTests.cs`
- No new dependencies, settings, or persisted data. Plain queries behave exactly as before.
- Status: implemented and passing tests but not yet committed; this change documents it.
