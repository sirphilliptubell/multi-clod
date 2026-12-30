using MultiClod.App.Deeplink;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class TrustedServerTests
{
    [Test]
    [Arguments("https://example.com", "https://example.com")]
    [Arguments("  HTTPS://Example.COM/a/session.zip?x=1  ", "https://example.com")]
    [Arguments("https://example.com:443", "https://example.com")]
    [Arguments("https://example.com:8443/a", "https://example.com:8443")]
    [Arguments("http://example.com:80", "http://example.com")]
    [Arguments("http://example.com:443", "http://example.com:443")]
    [Arguments("https://example.com@evil.test/a", "https://evil.test")]
    [Arguments("https://ex\u0430mple.com", "https://xn--exmple-4nf.com")]
    [Arguments("https://127.0.0.1:81", "https://127.0.0.1:81")]
    [Arguments("https://[::1]:81/a", "https://[::1]:81")]
    [Arguments(@"\\FileServer", @"\\fileserver")]
    [Arguments(@"\\fileserver\logs\a.zip", @"\\fileserver")]
    [Arguments("//fileserver/logs", @"\\fileserver")]
    [Arguments(@"\\host@SSL@443\share", @"\\host@ssl@443")]
    public async Task TryParse_ReducesToServerAndRoundTrips(string text, string expected)
    {
        var server = TrustedServer.TryParse(text);

        await Assert.That(server?.ToString()).IsEqualTo(expected);
        await Assert.That(TrustedServer.TryParse(expected)).IsEqualTo(server);
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("example.com")]
    [Arguments("*.example.com")]
    [Arguments("https://*.example.com")]
    [Arguments("https://")]
    [Arguments("ftp://example.com")]
    [Arguments("file://server/share")]
    [Arguments(@"C:\logs")]
    [Arguments(@"\\")]
    [Arguments(@"\\*")]
    [Arguments(@"\\?\C:\logs")]
    [Arguments(@"\\.\pipe\x")]
    [Arguments("\\\\file\u202Eserver")]
    public async Task TryParse_NotAServer_ReturnsNull(string? text)
    {
        await Assert.That(TrustedServer.TryParse(text)).IsNull();
    }

    [Test]
    [Arguments("https://example.com", "https://EXAMPLE.com/a.zip", true)]
    [Arguments("https://example.com", "http://example.com/a.zip", false)]
    [Arguments("https://example.com", "https://example.com:8443/a.zip", false)]
    [Arguments("https://example.com", "https://logs.example.com/a.zip", false)]
    [Arguments("https://example.com", "https://example.com.evil.test/a.zip", false)]
    [Arguments("https://example.com", "https://example.com@evil.test/a.zip", false)]
    [Arguments("https://example.com", @"\\example.com\share\a.zip", false)]
    [Arguments(@"\\fileserver", @"\\FILESERVER\logs\a.zip", true)]
    [Arguments(@"\\fileserver", @"\\fileserver@SSL@443\logs\a.zip", false)]
    [Arguments(@"\\fileserver", @"C:\fileserver\a.zip", false)]
    [Arguments("nonsense", "https://example.com/a.zip", false)]
    public async Task List_Contains_OnlyExactServers(string entry, string source, bool expected)
    {
        var server = DeeplinkSource.TryParse(source)!.Server;

        await Assert.That(TrustedServerList.Contains(["", entry], server)).IsEqualTo(expected);
    }

    [Test]
    public async Task List_Add_IgnoresDuplicatesInAnyCase()
    {
        var once = TrustedServerList.Add(["nonsense"], TrustedServer.TryParse("https://example.com")!);
        var twice = TrustedServerList.Add(once, TrustedServer.TryParse("HTTPS://EXAMPLE.COM/a")!);

        await Assert.That(string.Join(",", twice)).IsEqualTo("nonsense,https://example.com");
    }
}
