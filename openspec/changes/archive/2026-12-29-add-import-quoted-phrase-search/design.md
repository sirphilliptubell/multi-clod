# Design

## Context

`ClaudeSessionSearchService.SearchAsync` split the query on whitespace and streamed each transcript line by line, marking a file as a hit once every word had been seen (case-insensitive `Contains` per line). Matching runs on raw JSONL lines, not decoded text. See proposal.md for motivation.

## Goals / Non-Goals

**Goals:**
- Add quoted-phrase terms with minimal change to the streaming matcher.
- Keep parsing testable and separate from both the file scanning and the WPF window.

**Non-Goals:**
- Phrases spanning multiple lines, OR / NOT operators, escaped quotes inside a phrase, regex or whole-word matching.
- Decoding JSON before matching (so text containing JSON-escaped characters such as `\n` or `\"` will not match a phrase typed with the literal character).

## Decisions

- **Separate pure parser (`SearchTermParser.Parse` -> `SearchTerm(Text, IsQuoted)`).** The service only needs the term strings; the window needs `IsQuoted` for chips. One shared parser guarantees the chips show exactly what will be searched. Alternative: regex split inside the service - rejected as it would duplicate logic for the UI and is harder to test.
- **Matcher unchanged.** Terms become the same `string[]` fed to the existing per-line `Contains(..., OrdinalIgnoreCase)`. A phrase is just a term containing spaces, and untrimmed text falls out naturally. Alternative: a second matcher for phrases - unnecessary.
- **Lenient parsing.** An unclosed quote drops only the quote character; `""` is dropped. This keeps half-typed queries useful while the user is typing. Alternative: reject with an error message - rejected as hostile during typing.
- **De-duplication is case-insensitive and per kind**, so `cat "cat"` keeps both a word and a phrase term.
- **Chips built in code-behind on `TextChanged`**, in a `WrapPanel` that is collapsed unless a quote is present. Only phrases get the accent border and Consolas font, which also makes inner spaces visible. Alternative: an ItemsControl with templates/bindings - heavier than a throwaway list of up to a few dozen elements.
- **Visibility trigger is "any complete quoted phrase"** (parser output), not "any quote character", so a lone `"` does not flash the strip.

## Risks / Trade-offs

- [Phrase containing a character stored JSON-escaped (newline, quote, backslash) never matches] -> accepted, same limitation existing word search already has for such characters; noted as a non-goal.
- [Search text is no longer trimmed before parsing] -> intentional so trailing spaces inside an unclosed/closed quote survive; whitespace outside quotes is ignored by the parser anyway.
