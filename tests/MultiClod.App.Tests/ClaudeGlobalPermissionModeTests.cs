using MultiClod.App.ClaudeSettings;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class ClaudeGlobalPermissionModeTests
{
    [Test]
    [Arguments("default", "Manual")]
    [Arguments("manual", "Manual")]
    [Arguments("auto", "Auto")]
    [Arguments("acceptEdits", "Accept edits")]
    [Arguments("plan", "Plan")]
    [Arguments("dontAsk", "Don't ask")]
    [Arguments("bypassPermissions", "Bypass permissions")]
    [Arguments("somethingNew", "somethingNew")]
    public async Task GetName_MapsKnownValuesAndKeepsUnknownOnes(string value, string expected)
    {
        await Assert.That(ClaudeGlobalPermissionMode.GetName(value)).IsEqualTo(expected);
    }

    [Test]
    public async Task Known_ManualIsWrittenAsTheCanonicalValue()
    {
        await Assert.That(ClaudeGlobalPermissionMode.Known.Single(m => m.Name == "Manual").Value).IsEqualTo("default");
        await Assert.That(ClaudeGlobalPermissionMode.Normalize("manual")).IsEqualTo("default");
        await Assert.That(ClaudeGlobalPermissionMode.Normalize(null)).IsNull();
    }
}
