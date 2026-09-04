using System.Text;

namespace MultiClod.App.SessionLog.Parsing;

/// <summary>
/// Pure byte-level line-splitting shared by TranscriptFileTailer (buffered, multi-call) and
/// SessionCostFileProcessor (one-shot). Scans for '\n' (ASCII, so it never falls inside a
/// multi-byte UTF-8 sequence), trims a trailing '\r', and leaves a trailing torn (unterminated)
/// line unconsumed - callers see that reflected in ConsumedBytes being short of the input length.
/// </summary>
internal static class JsonlLineSplitter
{
    public readonly record struct Result(IReadOnlyList<string> Lines, int ConsumedBytes);

    public static Result ExtractCompleteLines(ReadOnlySpan<byte> bytes)
    {
        var lines = new List<string>();
        var lineStart = 0;

        for (var i = 0; i < bytes.Length; i++)
        {
            if (bytes[i] != (byte)'\n')
            {
                continue;
            }

            var length = i - lineStart;
            if (length > 0 && bytes[lineStart + length - 1] == (byte)'\r')
            {
                length--;
            }

            if (length > 0)
            {
                lines.Add(Encoding.UTF8.GetString(bytes.Slice(lineStart, length)));
            }

            lineStart = i + 1;
        }

        return new Result(lines, lineStart);
    }
}
