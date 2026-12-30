using MultiClod.App.Deeplink;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class DeeplinkUriTests
{
    private const string Scheme = DeeplinkProtocol.UriScheme;

    [Test]
    public async Task TryParse_OtherBuildsScheme_ReturnsFalse()
    {
        var otherScheme = Scheme == "multi-clod" ? "multi-clod-debug" : "multi-clod";

        var ok = DeeplinkUri.TryParse(otherScheme + "://open-session-log?url=x", out _);

        await Assert.That(ok).IsFalse();
    }

    [Test]
    public async Task TryParse_ValidHttpsSource_ExtractsDecodedUrl()
    {
        var raw = Scheme + "://open-session-log?url=" + Uri.EscapeDataString("https://example.com/session.zip");

        var ok = DeeplinkUri.TryParse(raw, out var source);

        await Assert.That(ok).IsTrue();
        await Assert.That(source).IsEqualTo("https://example.com/session.zip");
    }

    [Test]
    public async Task TryParse_ValidLocalPathSource_ExtractsDecodedPath()
    {
        var raw = Scheme + "://open-session-log?url=" + Uri.EscapeDataString(@"C:\temp\session.zip");

        var ok = DeeplinkUri.TryParse(raw, out var source);

        await Assert.That(ok).IsTrue();
        await Assert.That(source).IsEqualTo(@"C:\temp\session.zip");
    }

    [Test]
    public async Task TryParse_WrongScheme_ReturnsFalse()
    {
        var ok = DeeplinkUri.TryParse("https://open-session-log?url=x", out _);

        await Assert.That(ok).IsFalse();
    }

    [Test]
    public async Task TryParse_WrongHost_ReturnsFalse()
    {
        var ok = DeeplinkUri.TryParse(Scheme + "://do-something-else?url=x", out _);

        await Assert.That(ok).IsFalse();
    }

    [Test]
    public async Task TryParse_MissingUrlParam_ReturnsFalse()
    {
        var ok = DeeplinkUri.TryParse(Scheme + "://open-session-log?foo=bar", out _);

        await Assert.That(ok).IsFalse();
    }

    [Test]
    public async Task TryParse_EmptyUrlParam_ReturnsFalse()
    {
        var ok = DeeplinkUri.TryParse(Scheme + "://open-session-log?url=", out _);

        await Assert.That(ok).IsFalse();
    }

    [Test]
    public async Task TryParse_NotAUri_ReturnsFalse()
    {
        var ok = DeeplinkUri.TryParse("not a uri at all", out _);

        await Assert.That(ok).IsFalse();
    }
}
