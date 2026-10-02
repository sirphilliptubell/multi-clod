using ClosedXML.Excel;

namespace MultiClod.App.BatchStart;

/// <summary>
/// Writes the .xlsx template "Save Template" hands back to the user - headers
/// BatchStartRowParser.ExpectedHeaders validates against, plus one example row illustrating the
/// expected shape of each optional column.
/// </summary>
internal static class BatchStartTemplateWriter
{
    internal static void Write(string filePath)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Sessions");

        for (var i = 0; i < BatchStartRowParser.ExpectedHeaders.Length; i++)
        {
            sheet.Cell(1, i + 1).Value = BatchStartRowParser.ExpectedHeaders[i];
        }

        sheet.Cell(2, 1).Value = "the name of the session in Multi-Clod";
        sheet.Cell(2, 2).Value = "optional: the prompt to give claude";
        sheet.Cell(2, 3).Value = "<the full path of the directory to start claude in>";
        sheet.Cell(2, 4).Value = "optional: existing branch to base a new worktree on - blank uses the current branch";
        sheet.Cell(2, 5).Value = "optional: branch to check out (or create) in the new worktree - blank reuses From Branch";

        sheet.Columns().AdjustToContents();
        workbook.SaveAs(filePath);
    }
}
