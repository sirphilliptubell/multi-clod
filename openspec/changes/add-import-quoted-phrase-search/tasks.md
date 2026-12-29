# Tasks

## 1. Term parsing and matching

- [x] 1.1 Add `Import/SearchTermParser.cs` (words, quoted phrases kept verbatim, unclosed quote ignored, `""` dropped, case-insensitive de-dup); verified by `SearchTermParser_MixedQuotesAndWords_KeepsQuotedTextVerbatim`
- [x] 1.2 Make `ClaudeSessionSearchService.SearchAsync` use the parser's terms; verified by `SearchAsync_QuotedPhrase_MatchesWholePhraseUntrimmed` and `SearchAsync_QuotedPhraseWordsNotAdjacent_ReturnsNoHit`, with the existing word-search tests still passing

## 2. Import window

- [x] 2.1 Add the chip row (`TermsPanel`), shown only when the query contains a quoted phrase, with phrases accent-outlined and monospaced, updated on `TextChanged`; verify by running the app and typing `"The cat " hat`
- [x] 2.2 Validate the query via the parser (not `Trim`) and mention double quotes in the empty-query hint; verify an empty or `""` query shows the hint and starts no search

## 3. Integration

- [x] 3.1 Build the app and run the full test suite; verified: 0 build errors, 333 tests pass
- [ ] 3.2 Manually confirm in the running app that quoted searches return fewer false positives and the chips render as specified (not yet viewed on screen)
- [ ] 3.3 Commit the implementation together with this change

## Workflow follow-up

- Archive the change once the implementation is committed and verified (sync specs on archive).
