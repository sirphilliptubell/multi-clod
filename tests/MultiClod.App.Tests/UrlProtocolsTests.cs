using MultiClod.App.Deeplink;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class UrlProtocolsTests
{
    [Test]
    public async Task All_ContainsBothSchemes()
    {
        var schemes = UrlProtocols.All.Select(p => p.Scheme).ToList();

        await Assert.That(schemes).Contains("multi-clod");
        await Assert.That(schemes).Contains("multiclod");
    }

    [Test]
    public async Task RegistryKeyPath_IsUnderHkcuClasses()
    {
        var protocol = new UrlProtocol("multiclod", "x");

        await Assert.That(protocol.RegistryKeyPath).IsEqualTo(@"Software\Classes\multiclod");
    }

    [Test]
    public async Task BuildOpenCommand_QuotesExeAndPlaceholder()
    {
        var command = UrlProtocols.BuildOpenCommand(@"C:\Program Files\MultiClod\MultiClod.App.exe");

        await Assert.That(command).IsEqualTo("\"C:\\Program Files\\MultiClod\\MultiClod.App.exe\" \"%1\"");
    }

    [Test]
    [Arguments("multi-clod")]
    [Arguments("multiclod")]
    [Arguments("MULTICLOD")]
    public async Task IsRegisteredScheme_RegisteredScheme_ReturnsTrue(string scheme)
    {
        await Assert.That(UrlProtocols.IsRegisteredScheme(scheme)).IsTrue();
    }

    [Test]
    [Arguments("https")]
    [Arguments("")]
    [Arguments(null)]
    public async Task IsRegisteredScheme_OtherScheme_ReturnsFalse(string? scheme)
    {
        await Assert.That(UrlProtocols.IsRegisteredScheme(scheme)).IsFalse();
    }

    [Test]
    [Arguments("multi-clod://open-session-log?url=x", true)]
    [Arguments("multiclod://sessions/start/batch?uri=x", true)]
    [Arguments("https://example.com/x", false)]
    [Arguments("--from-here", false)]
    [Arguments(@"C:\temp", false)]
    public async Task IsLinkArgument_RecognizesOnlyRegisteredSchemes(string argument, bool expected)
    {
        await Assert.That(UrlProtocols.IsLinkArgument(argument)).IsEqualTo(expected);
    }
}
