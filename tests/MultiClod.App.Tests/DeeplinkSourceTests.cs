using MultiClod.App.Deeplink;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class DeeplinkSourceTests
{
    [Test]
    [Arguments("https://example.com/a.zip", "Web", "https://example.com/a.zip", "https://example.com")]
    [Arguments("https://ex\u0430mple.com/a.zip", "Web", "https://xn--exmple-4nf.com/a.zip", "https://xn--exmple-4nf.com")]
    [Arguments(@"\\server\share\a.zip", "NetworkShare", @"\\server\share\a.zip", @"\\server")]
    [Arguments("//server/share/a.zip", "NetworkShare", @"\\server\share\a.zip", @"\\server")]
    [Arguments(@"\/server\share/a.zip", "NetworkShare", @"\\server\share\a.zip", @"\\server")]
    [Arguments(@"\\server\share\..\..\other\a.zip", "NetworkShare", @"\\server\share\other\a.zip", @"\\server")]
    [Arguments(@"C:\logs\a.zip", "LocalFile", @"C:\logs\a.zip", null)]
    [Arguments("C:/logs/x/../a.zip", "LocalFile", @"C:\logs\a.zip", null)]
    public async Task TryParse_Supported(string raw, string kind, string address, string? server)
    {
        var source = DeeplinkSource.TryParse(raw)!;

        await Assert.That(source.Kind.ToString()).IsEqualTo(kind);
        await Assert.That(source.Address).IsEqualTo(address);
        await Assert.That(source.Server?.ToString()).IsEqualTo(server);
    }

    [Test]
    [Arguments("")]
    [Arguments("ftp://example.com/a.zip")]
    [Arguments("file://server/share/a.zip")]
    [Arguments("file:///C:/a.zip")]
    [Arguments(@"logs\a.zip")]
    [Arguments(@"\logs\a.zip")]
    [Arguments("C:a.zip")]
    [Arguments(@"\\?\C:\a.zip")]
    [Arguments(@"\\?\UNC\server\share\a.zip")]
    [Arguments("//?/UNC/server/share/a.zip")]
    [Arguments(@"\\.\pipe\x")]
    [Arguments("//./pipe/x")]
    [Arguments(@"\??\C:\a.zip")]
    [Arguments(@"\\server")]
    [Arguments(@"\\server\")]
    [Arguments(@"\\server\..\evil\a.zip")]
    [Arguments(@"\\..\evil\a.zip")]
    [Arguments(@"\\\server\share\a.zip")]
    [Arguments("C:\\a\0.zip")]
    public async Task TryParse_Unsupported_ReturnsNull(string raw)
    {
        await Assert.That(DeeplinkSource.TryParse(raw)).IsNull();
    }

    [Test]
    public async Task ToDisplayText_EscapesInvisibleCharacters()
    {
        await Assert.That(DeeplinkSource.ToDisplayText("C:\\a\u202Epiz\n.zip")).IsEqualTo(@"C:\a\u202Epiz\u000A.zip");
    }
}
