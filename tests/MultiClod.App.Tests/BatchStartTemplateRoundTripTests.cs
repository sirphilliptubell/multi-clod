using ClosedXML.Excel;
using MultiClod.App.BatchStart;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

/// <summary>
/// Exercises the real "Save Template" -> "Browse" path through an actual file on disk, rather
/// than an in-memory IXLWorksheet - catches anything BatchStartRowParserTests' fakes can't, e.g.
/// a ClosedXML save/load mismatch.
/// </summary>
public sealed class BatchStartTemplateRoundTripTests
{
    [Test]
    public async Task WriteThenParse_ExampleRow_RoundTrips()
    {
        var filePath = Path.Combine(Path.GetTempPath(), $"MultiClod.App.Tests.{Guid.NewGuid()}.xlsx");
        try
        {
            BatchStartTemplateWriter.Write(filePath);

            using var workbook = new XLWorkbook(filePath);
            var sheet = workbook.Worksheets.First();
            var (headerError, rows) = BatchStartRowParser.Parse(sheet);

            await Assert.That(headerError).IsNull();
            await Assert.That(rows.Count).IsEqualTo(1);
            await Assert.That(rows[0].SessionName).IsEqualTo("the name of the session in Multi-Clod");
            await Assert.That(rows[0].Directory).IsEqualTo("<the full path of the directory to start claude in>");
        }
        finally
        {
            File.Delete(filePath);
        }
    }
}
