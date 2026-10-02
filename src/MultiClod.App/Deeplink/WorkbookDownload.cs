using System.IO;

namespace MultiClod.App.Deeplink;

/// <summary>
/// Sanity check on a fetched Batch Start workbook before it is handed to the Batch Start window.
/// An .xlsx is a zip, so it starts with "PK"; anything else - typically an HTML sign-in page that
/// an unauthenticated download got redirected to - is reported as "didn't return a workbook"
/// rather than surfacing the workbook parser's much less helpful complaint about a corrupt file.
/// </summary>
internal static class WorkbookDownload
{
    public static void EnsureLooksLikeWorkbook(string path, string source)
    {
        Span<byte> header = stackalloc byte[2];
        int read;
        using (var stream = File.OpenRead(path))
        {
            read = stream.Read(header);
        }

        if (read < 2 || header[0] != (byte)'P' || header[1] != (byte)'K')
        {
            throw new DeeplinkImportException(
                $"{source} did not return an Excel workbook. If it needs you to sign in, download the file and open it with Browse... in Batch Start instead.");
        }
    }
}
