namespace MultiClod.App.Import;

/// <summary>One term of a parsed search query. <see cref="Text"/> is verbatim for a quoted phrase (inner spaces kept on purpose, e.g. "cat " won't match "catalog").</summary>
internal sealed record SearchTerm(string Text, bool IsQuoted);

/// <summary>
/// Splits a free-text query into terms: whitespace-separated words, plus double-quoted phrases that
/// are kept whole and untrimmed - <c>"The cat " "in the" hat</c> is three terms. An unclosed quote
/// is ignored (the text after it is split into plain words) and an empty <c>""</c> is dropped, so a
/// half-typed query still behaves sensibly. Duplicates (case-insensitive) collapse to the first.
/// </summary>
internal static class SearchTermParser
{
    public static IReadOnlyList<SearchTerm> Parse(string query)
    {
        var terms = new List<SearchTerm>();
        var seen = new HashSet<(string, bool)>();
        var i = 0;

        void Add(string text, bool quoted)
        {
            if (text.Length > 0 && seen.Add((text.ToUpperInvariant(), quoted)))
            {
                terms.Add(new SearchTerm(text, quoted));
            }
        }

        while (i < query.Length)
        {
            var c = query[i];
            if (char.IsWhiteSpace(c))
            {
                i++;
            }
            else if (c == '"')
            {
                var close = query.IndexOf('"', i + 1);
                if (close < 0)
                {
                    i++; // unclosed - drop just the quote, the rest parses as plain words
                }
                else
                {
                    Add(query.Substring(i + 1, close - i - 1), quoted: true);
                    i = close + 1;
                }
            }
            else
            {
                var start = i;
                while (i < query.Length && !char.IsWhiteSpace(query[i]) && query[i] != '"')
                {
                    i++;
                }

                Add(query.Substring(start, i - start), quoted: false);
            }
        }

        return terms;
    }
}
