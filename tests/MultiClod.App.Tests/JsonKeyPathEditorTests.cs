using System.Text.Json.Nodes;
using MultiClod.App.ClaudeSettings.Json;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class JsonKeyPathEditorTests
{
    private static JsonObject Doc(string json) => JsonKeyPathEditor.Parse(json);

    private static string Compact(JsonObject root) => root.ToJsonString();

    [Test]
    public async Task SetValue_LeavesOtherKeysUntouchedAndInOrder()
    {
        var root = Doc("""{"b":1,"a":{"x":true},"c":[1,2]}""");

        var changed = JsonKeyPathEditor.SetValue(root, new JsonPath("a", "y"), JsonValue.Create("v"));

        await Assert.That(changed).IsTrue();
        await Assert.That(Compact(root)).IsEqualTo("""{"b":1,"a":{"x":true,"y":"v"},"c":[1,2]}""");
    }

    [Test]
    public async Task SetValue_CreatesIntermediateObjects()
    {
        var root = Doc("{}");

        JsonKeyPathEditor.SetValue(root, new JsonPath("autoMode", "classifyAllShell"), JsonValue.Create(true));

        await Assert.That(Compact(root)).IsEqualTo("""{"autoMode":{"classifyAllShell":true}}""");
    }

    [Test]
    public async Task SetValue_SameValue_IsNoChange()
    {
        var root = Doc("""{"a":{"x":1}}""");

        var changed = JsonKeyPathEditor.SetValue(root, new JsonPath("a", "x"), JsonValue.Create(1));

        await Assert.That(changed).IsFalse();
    }

    [Test]
    public async Task SetValue_NonObjectIntermediate_Throws()
    {
        var root = Doc("""{"a":"text"}""");

        await Assert.That(() => JsonKeyPathEditor.SetValue(root, new JsonPath("a", "x"), JsonValue.Create(1)))
            .Throws<SettingsFormatException>();
    }

    [Test]
    public async Task AddToArray_AppendsAfterExistingEntries()
    {
        var root = Doc("""{"autoMode":{"allow":["one"]},"model":"sonnet"}""");

        var changed = JsonKeyPathEditor.AddToArray(root, new JsonPath("autoMode", "allow"), JsonValue.Create("two")!);

        await Assert.That(changed).IsTrue();
        await Assert.That(Compact(root)).IsEqualTo("""{"autoMode":{"allow":["one","two"]},"model":"sonnet"}""");
    }

    [Test]
    public async Task AddToArray_CreatesArrayAndParents()
    {
        var root = Doc("");

        JsonKeyPathEditor.AddToArray(root, new JsonPath("autoMode", "allow"), JsonValue.Create("one")!);

        await Assert.That(Compact(root)).IsEqualTo("""{"autoMode":{"allow":["one"]}}""");
    }

    [Test]
    public async Task AddToArray_Duplicate_IsNoChange()
    {
        var root = Doc("""{"a":["one"]}""");

        var changed = JsonKeyPathEditor.AddToArray(root, new JsonPath("a"), JsonValue.Create("one")!);

        await Assert.That(changed).IsFalse();
        await Assert.That(Compact(root)).IsEqualTo("""{"a":["one"]}""");
    }

    [Test]
    public async Task AddToArray_TargetNotAnArray_Throws()
    {
        var root = Doc("""{"a":{"b":1}}""");

        await Assert.That(() => JsonKeyPathEditor.AddToArray(root, new JsonPath("a"), JsonValue.Create("x")!))
            .Throws<SettingsFormatException>();
    }

    [Test]
    public async Task RemoveFromArray_EmptiedArrayAndParentArePruned_SiblingsKept()
    {
        var root = Doc("""{"autoMode":{"allow":["only"]},"model":"sonnet"}""");

        var changed = JsonKeyPathEditor.RemoveFromArray(root, new JsonPath("autoMode", "allow"), e => e?.GetValue<string>() == "only");

        await Assert.That(changed).IsTrue();
        await Assert.That(Compact(root)).IsEqualTo("""{"model":"sonnet"}""");
    }

    [Test]
    public async Task RemoveFromArray_ParentWithOtherKeysIsKept()
    {
        var root = Doc("""{"autoMode":{"allow":["only"],"classifyAllShell":true}}""");

        JsonKeyPathEditor.RemoveFromArray(root, new JsonPath("autoMode", "allow"), e => e?.GetValue<string>() == "only");

        await Assert.That(Compact(root)).IsEqualTo("""{"autoMode":{"classifyAllShell":true}}""");
    }

    [Test]
    public async Task RemoveFromArray_NoMatchOrMissingPath_IsNoChange()
    {
        var root = Doc("""{"a":{"b":["x"]}}""");

        var noMatch = JsonKeyPathEditor.RemoveFromArray(root, new JsonPath("a", "b"), e => false);
        var missing = JsonKeyPathEditor.RemoveFromArray(root, new JsonPath("zzz", "b"), e => true);

        await Assert.That(noMatch).IsFalse();
        await Assert.That(missing).IsFalse();
    }

    [Test]
    public async Task Remove_PrunesEmptiedAncestors_ButNeverTheRoot()
    {
        var root = Doc("""{"autoMode":{"classifyAllShell":true}}""");

        var changed = JsonKeyPathEditor.Remove(root, new JsonPath("autoMode", "classifyAllShell"));

        await Assert.That(changed).IsTrue();
        await Assert.That(Compact(root)).IsEqualTo("{}");
    }

    [Test]
    public async Task Remove_MissingPath_IsNoChange()
    {
        var root = Doc("""{"a":1}""");

        await Assert.That(JsonKeyPathEditor.Remove(root, new JsonPath("a", "b"))).IsFalse();
        await Assert.That(JsonKeyPathEditor.Remove(root, new JsonPath("zzz"))).IsFalse();
    }

    [Test]
    public async Task ReplaceInArray_ReplacesInPlace_KeepingPositions()
    {
        var root = Doc("""{"a":["one","two","three"]}""");

        var changed = JsonKeyPathEditor.ReplaceInArray(root, new JsonPath("a"), 1, JsonValue.Create("two")!, JsonValue.Create("TWO")!);

        await Assert.That(changed).IsTrue();
        await Assert.That(Compact(root)).IsEqualTo("""{"a":["one","TWO","three"]}""");
    }

    [Test]
    public async Task ReplaceInArray_ExpectedValueMismatch_ThrowsConflict_AndLeavesDocument()
    {
        var root = Doc("""{"a":["one","two"]}""");

        await Assert.That(() => JsonKeyPathEditor.ReplaceInArray(root, new JsonPath("a"), 1, JsonValue.Create("nope")!, JsonValue.Create("x")!))
            .Throws<SettingsConflictException>();
        await Assert.That(Compact(root)).IsEqualTo("""{"a":["one","two"]}""");
    }

    [Test]
    public async Task ReplaceInArray_IndexOutOfRangeOrPathGone_ThrowsConflict()
    {
        var root = Doc("""{"a":["one"]}""");

        await Assert.That(() => JsonKeyPathEditor.ReplaceInArray(root, new JsonPath("a"), 5, JsonValue.Create("one")!, JsonValue.Create("x")!))
            .Throws<SettingsConflictException>();
        await Assert.That(() => JsonKeyPathEditor.ReplaceInArray(root, new JsonPath("gone"), 0, JsonValue.Create("one")!, JsonValue.Create("x")!))
            .Throws<SettingsConflictException>();
    }

    [Test]
    public async Task TryGetNode_ReturnsNodeOrFalse()
    {
        var root = Doc("""{"a":{"b":[1]}}""");

        var found = JsonKeyPathEditor.TryGetNode(root, new JsonPath("a", "b"), out var node);
        var missing = JsonKeyPathEditor.TryGetNode(root, new JsonPath("a", "zzz"), out _);
        var throughNonObject = JsonKeyPathEditor.TryGetNode(root, new JsonPath("a", "b", "c"), out _);

        await Assert.That(found).IsTrue();
        await Assert.That(node is JsonArray).IsTrue();
        await Assert.That(missing).IsFalse();
        await Assert.That(throughNonObject).IsFalse();
    }

    [Test]
    public async Task Parse_EmptyAndWhitespace_AreEmptyObject()
    {
        await Assert.That(Compact(Doc(""))).IsEqualTo("{}");
        await Assert.That(Compact(Doc("  \r\n "))).IsEqualTo("{}");
    }

    [Test]
    public async Task Parse_RejectsCommentsTrailingCommasAndNonObjectRoots()
    {
        await Assert.That(() => JsonKeyPathEditor.Parse("""{"a":1 // note""" + "\n}"))
            .Throws<SettingsFormatException>();
        await Assert.That(() => JsonKeyPathEditor.Parse("""{"a":[1,],}"""))
            .Throws<SettingsFormatException>();
        await Assert.That(() => JsonKeyPathEditor.Parse("[1,2]"))
            .Throws<SettingsFormatException>();
        await Assert.That(() => JsonKeyPathEditor.Parse("{ not json"))
            .Throws<SettingsFormatException>();
    }

    [Test]
    public async Task Parse_ToleratesLeadingByteOrderMark()
    {
        var root = Doc("\uFEFF{\"a\":1}");

        await Assert.That(Compact(root)).IsEqualTo("""{"a":1}""");
    }
}
