using System.IO;
using MultiClod.App.Deeplink;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class WorkbookDownloadTests
{
    [Test]
    public async Task EnsureLooksLikeWorkbook_ZipSignature_Passes()
    {
        var path = WriteTemp([(byte)'P', (byte)'K', 3, 4]);

        try
        {
            await Assert.That(() => WorkbookDownload.EnsureLooksLikeWorkbook(path, "https://example.com/plan.xlsx"))
                .ThrowsNothing();
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public async Task EnsureLooksLikeWorkbook_HtmlSignInPage_ThrowsWithSignInHint()
    {
        var path = WriteTemp("<html><body>Sign in</body></html>"u8.ToArray());

        try
        {
            await Assert.That(() => WorkbookDownload.EnsureLooksLikeWorkbook(path, "https://example.com/plan.xlsx"))
                .Throws<DeeplinkImportException>()
                .WithMessageContaining("did not return an Excel workbook");
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public async Task EnsureLooksLikeWorkbook_EmptyFile_Throws()
    {
        var path = WriteTemp([]);

        try
        {
            await Assert.That(() => WorkbookDownload.EnsureLooksLikeWorkbook(path, "https://example.com/plan.xlsx"))
                .Throws<DeeplinkImportException>();
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static string WriteTemp(byte[] content)
    {
        var path = Path.Combine(Path.GetTempPath(), $"mc-workbook-{Guid.NewGuid():N}.xlsx");
        File.WriteAllBytes(path, content);
        return path;
    }
}
