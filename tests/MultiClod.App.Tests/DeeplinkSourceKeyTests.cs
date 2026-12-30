using MultiClod.App.Deeplink;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class DeeplinkSourceKeyTests
{
    [Test]
    public async Task Normalize_HttpsUrl_ReturnsCanonicalUriString()
    {
        var key = DeeplinkSourceKey.Normalize(DeeplinkSource.TryParse("https://example.com/session.zip")!);

        await Assert.That(key).IsEqualTo("https://example.com/session.zip");
    }

    [Test]
    public async Task Normalize_LocalPath_IsCaseInsensitive()
    {
        var lower = DeeplinkSourceKey.Normalize(DeeplinkSource.TryParse(@"c:\temp\session.zip")!);
        var upper = DeeplinkSourceKey.Normalize(DeeplinkSource.TryParse(@"C:\TEMP\SESSION.ZIP")!);

        await Assert.That(lower).IsEqualTo(upper);
    }

    [Test]
    public async Task Normalize_DifferentPaths_ProduceDifferentKeys()
    {
        var first = DeeplinkSourceKey.Normalize(DeeplinkSource.TryParse(@"C:\temp\a.zip")!);
        var second = DeeplinkSourceKey.Normalize(DeeplinkSource.TryParse(@"C:\temp\b.zip")!);

        await Assert.That(first).IsNotEqualTo(second);
    }

    [Test]
    public async Task Normalize_HttpAndHttpsOfSameHost_ProduceDifferentKeys()
    {
        var http = DeeplinkSourceKey.Normalize(DeeplinkSource.TryParse("http://example.com/session.zip")!);
        var https = DeeplinkSourceKey.Normalize(DeeplinkSource.TryParse("https://example.com/session.zip")!);

        await Assert.That(http).IsNotEqualTo(https);
    }
}
