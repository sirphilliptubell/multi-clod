using MultiClod.App.ClaudeSettings;
using MultiClod.App.ClaudeSettings.Json;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class AutoModeSettingsParserTests
{
    private static AutoModeSettings Parse(string json) => AutoModeSettingsParser.Parse(JsonKeyPathEditor.Parse(json));

    [Test]
    public async Task NoAutoMode_AllListsEmpty_NothingOn()
    {
        var settings = Parse("""{"model":"sonnet"}""");

        await Assert.That(settings.ClassifyAllShell).IsFalse();
        foreach (var kind in AutoModeListKinds.All)
        {
            await Assert.That(settings.Get(kind).Entries.Count).IsEqualTo(0);
            await Assert.That(settings.Get(kind).IncludesDefaults).IsFalse();
        }
    }

    [Test]
    public async Task ExistingValues_AreSplitByList()
    {
        var settings = Parse("""{"autoMode":{"environment":["a","b"],"hard_deny":["never"],"classifyAllShell":true}}""");

        await Assert.That(settings.Get(AutoModeListKind.Environment).Entries.Select(e => e.Text)).IsEquivalentTo(new[] { "a", "b" });
        await Assert.That(settings.Get(AutoModeListKind.HardDeny).Entries.Select(e => e.Text)).IsEquivalentTo(new[] { "never" });
        await Assert.That(settings.Get(AutoModeListKind.Allow).Entries.Count).IsEqualTo(0);
        await Assert.That(settings.ClassifyAllShell).IsTrue();
    }

    [Test]
    public async Task DefaultsMarker_BecomesFlag_NotRow_AndIndicesStayStored()
    {
        var settings = Parse("""{"autoMode":{"soft_deny":["$defaults","x","y"]}}""");

        var list = settings.Get(AutoModeListKind.SoftDeny);
        await Assert.That(list.IncludesDefaults).IsTrue();
        await Assert.That(list.Entries.Select(e => (e.Index, e.Text))).IsEquivalentTo(new[] { (1, "x"), (2, "y") });
    }

    [Test]
    public async Task NonStringEntry_IsReadOnlyRow()
    {
        var settings = Parse("""{"autoMode":{"allow":["text",42]}}""");

        var entries = settings.Get(AutoModeListKind.Allow).Entries;
        await Assert.That(entries[0].IsEditable).IsTrue();
        await Assert.That(entries[1].IsEditable).IsFalse();
        await Assert.That(entries[1].RawJson).IsEqualTo("42");
    }

    [Test]
    public async Task JsonNullAutoModeOrList_IsTreatedAsAbsent()
    {
        var settings = Parse("""{"autoMode":{"allow":null}}""");
        var settings2 = Parse("""{"autoMode":null}""");

        await Assert.That(settings.Get(AutoModeListKind.Allow).Entries.Count).IsEqualTo(0);
        await Assert.That(settings2.ClassifyAllShell).IsFalse();
    }

    [Test]
    [Arguments("""{"autoMode":"text"}""")]
    [Arguments("""{"autoMode":["a"]}""")]
    [Arguments("""{"autoMode":{"allow":{"x":1}}}""")]
    [Arguments("""{"autoMode":{"environment":"one"}}""")]
    [Arguments("""{"autoMode":{"classifyAllShell":"yes"}}""")]
    public async Task UnexpectedTypes_AreRejected(string json)
    {
        await Assert.That(() => Parse(json)).Throws<SettingsFormatException>();
    }
}
