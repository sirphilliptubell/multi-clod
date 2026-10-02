using System;

namespace MultiClod.App.BatchStart;

/// <summary>
/// Makes an arbitrary string safe to embed as the trailing argument of MainWindow.LaunchSession's
/// command line - which is a single raw string passed verbatim to Win32 CreateProcess via
/// `cmd.exe /c &lt;command&gt;` (no argv array), so both cmd.exe's own tokenizer and the target
/// process's CRT-style argv unquoting see the exact same text.
///
/// Empirically verified (via a throwaway argv-echoing helper launched through the same
/// `cmd.exe /c` path this app uses) rather than assumed from general cmd.exe folklore:
/// - Double-quoting alone already neutralizes &amp; | &lt; &gt; ( ) ! as literal text - cmd.exe's
///   operator recognition respects quote state, so none of those need caret-escaping.
/// - `%` is the one character quoting does NOT neutralize - cmd.exe still attempts %VAR%
///   expansion even inside a quoted argument. Caret-escaping a `%` while inside quotes does
///   suppress the expansion, but the caret itself is inert there and survives into the delivered
///   text (confirmed: "^%" inside quotes stays "^%", not "%") - corrupting the argument. The fix
///   is to toggle out of quotes around each `%` ("segment"^%"segment") so the caret is in an
///   unquoted position, where cmd.exe actually consumes it, leaving a single literal `%`. Closing
///   and reopening a quote in a pair like this never changes cmd's overall quote parity, so it
///   can't expose later text to operator interpretation.
/// - A literal embedded double-quote is deliberately not supported: cmd.exe's quote-state
///   tracking is a simple toggle on every literal '"' character, with no awareness of the CRT's
///   own backslash-escaping convention for embedded quotes - so an escaped embedded quote can
///   desynchronize cmd's quote parity from the CRT's, which could expose later text to operator
///   interpretation in a way that's very hard to reason about safely. Rejecting it outright is
///   simpler and safer than a fragile escape for what should be a rare case in a prompt.
/// </summary>
internal static class CommandLineArgumentEscaper
{
    internal static string ToCmdSafeArgument(string rawText)
    {
        if (rawText.Contains('"'))
        {
            throw new ArgumentException("rawText must not contain a double-quote character - see BatchStartRowViewModel.PromptError, the validation that should have caught this first.", nameof(rawText));
        }

        var flattened = rawText.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\\n");

        var trailingBackslashCount = 0;
        while (trailingBackslashCount < flattened.Length && flattened[^(trailingBackslashCount + 1)] == '\\')
        {
            trailingBackslashCount++;
        }

        if (trailingBackslashCount > 0)
        {
            flattened = flattened[..^trailingBackslashCount] + new string('\\', trailingBackslashCount * 2);
        }

        var segments = flattened.Split('%');
        return "\"" + string.Join("\"^%\"", segments) + "\"";
    }
}
