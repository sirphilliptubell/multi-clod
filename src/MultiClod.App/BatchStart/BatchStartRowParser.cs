using ClosedXML.Excel;

namespace MultiClod.App.BatchStart;

/// <summary>
/// Reads rows out of a "Browse"-d .xlsx workbook into <see cref="BatchStartParsedRow"/>s - the
/// counterpart to <see cref="BatchStartTemplateWriter"/>, which writes the file this expects.
/// </summary>
internal static class BatchStartRowParser
{
    internal static readonly string[] ExpectedHeaders = ["Session Name", "Prompt", "Directory", "From Branch", "To Branch"];

    /// <summary>
    /// Null <c>HeaderError</c> means the header row matched and <c>Rows</c> is populated (possibly
    /// empty, if the sheet has no data rows at all). Reads starting at row 2 until the first row
    /// where both Session Name and Prompt are blank - Directory/From Branch/To Branch being blank
    /// never stops parsing, since they're optional per-row modifiers rather than part of the stop
    /// condition.
    /// </summary>
    internal static (string? HeaderError, IReadOnlyList<BatchStartParsedRow> Rows) Parse(IXLWorksheet sheet)
    {
        for (var i = 0; i < ExpectedHeaders.Length; i++)
        {
            var actual = sheet.Cell(1, i + 1).GetString().Trim();
            if (actual != ExpectedHeaders[i])
            {
                var columnLetter = (char)('A' + i);
                return ($"Cell {columnLetter}1 must be \"{ExpectedHeaders[i]}\" (found \"{actual}\").", []);
            }
        }

        var rows = new List<BatchStartParsedRow>();
        var unnamedCount = 0;
        var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 1;

        for (var rowNumber = 2; rowNumber <= lastRow; rowNumber++)
        {
            var sessionName = sheet.Cell(rowNumber, 1).GetString().Trim();
            var prompt = sheet.Cell(rowNumber, 2).GetString().Trim();

            if (sessionName.Length == 0 && prompt.Length == 0)
            {
                break;
            }

            if (sessionName.Length == 0)
            {
                sessionName = $"Unnamed {unnamedCount}";
                unnamedCount++;
            }

            var directory = sheet.Cell(rowNumber, 3).GetString().Trim();
            var fromBranch = sheet.Cell(rowNumber, 4).GetString().Trim();
            var toBranch = sheet.Cell(rowNumber, 5).GetString().Trim();

            rows.Add(new BatchStartParsedRow(sessionName, prompt, directory, fromBranch, toBranch));
        }

        return (null, rows);
    }
}
