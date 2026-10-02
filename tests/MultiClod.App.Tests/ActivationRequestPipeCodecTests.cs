using MultiClod.App.Activation;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class ActivationRequestPipeCodecTests
{
    [Test]
    public async Task RoundTrip_UrlLink_PreservesLink()
    {
        var request = ActivationRequest.UrlLink("multiclod://sessions/start/batch?uri=https%3A%2F%2Fa%2Fb.xlsx");

        var decoded = ActivationRequestPipeCodec.Decode(ActivationRequestPipeCodec.Encode(request));

        await Assert.That(decoded).IsEqualTo(request);
    }

    [Test]
    public async Task RoundTrip_FromHere_PreservesDirectory()
    {
        var request = ActivationRequest.FromHere(@"C:\some dir");

        var decoded = ActivationRequestPipeCodec.Decode(ActivationRequestPipeCodec.Encode(request));

        await Assert.That(decoded).IsEqualTo(request);
    }

    [Test]
    public async Task RoundTrip_NullRequest_StaysNull()
    {
        await Assert.That(ActivationRequestPipeCodec.Encode(null)).IsEqualTo(string.Empty);
        await Assert.That(ActivationRequestPipeCodec.Decode(string.Empty)).IsNull();
    }

    [Test]
    public async Task Decode_LegacyDeeplinkTag_DegradesToForegroundOnly()
    {
        await Assert.That(ActivationRequestPipeCodec.Decode("DL\thttps://example.com/s.zip")).IsNull();
    }
}
