using System.Text.Json.Nodes;
using MultiClod.App.ClaudeSettings;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class ClaudeAttributionTests
{
    [Test]
    [Arguments("{}", "Default (on)", "Default (on)", "Default (on)")]
    [Arguments("""{ "attribution": {} }""", "Default (on)", "Default (on)", "Default (on)")]
    [Arguments("""{ "attribution": false }""", "Off", "Off", "Off")]
    [Arguments("""{ "attribution": { "commit": "", "sessionUrl": true } }""", "Off", "Default (on)", "On")]
    [Arguments("""{ "attribution": { "pr": "By me" } }""", "Default (on)", "Custom text (set in the file)", "Default (on)")]
    [Arguments("""{ "attribution": { "commit": 5, "sessionUrl": "no" } }""", "5 (not recognized)", "Default (on)", "\"no\" (not recognized)")]
    [Arguments("""{ "attribution": "x" }""", "\"x\" (not recognized)", "\"x\" (not recognized)", "\"x\" (not recognized)")]
    [Arguments("""{ "attribution": null }""", "null (not recognized)", "null (not recognized)", "null (not recognized)")]
    [Arguments("""{ "includeCoAuthoredBy": false }""", "Off", "Off", "Default (on)")]
    [Arguments("""{ "includeCoAuthoredBy": true }""", "Default (on)", "Default (on)", "Default (on)")]
    [Arguments("""{ "includeCoAuthoredBy": false, "attribution": { "sessionUrl": false } }""", "Off", "Off", "Off")]
    [Arguments("""{ "includeCoAuthoredBy": false, "attribution": { "pr": "" } }""", "Default (on)", "Off", "Default (on)")]
    public async Task Read_ShowsTheEffectOfEveryForm(string json, string commit, string pullRequest, string sessionLink)
    {
        var attribution = ClaudeAttribution.Read(JsonNode.Parse(json)!.AsObject());

        await Assert.That(attribution.Resolve(ClaudeChoiceSetting.CommitCredit).Label).IsEqualTo(commit);
        await Assert.That(attribution.Resolve(ClaudeChoiceSetting.PullRequestCredit).Label).IsEqualTo(pullRequest);
        await Assert.That(attribution.Resolve(ClaudeChoiceSetting.SessionLink).Label).IsEqualTo(sessionLink);
    }

    [Test]
    // Setting and removing plain parts.
    [Arguments("{}", "commit", "\"\"", """{"attribution":{"commit":""}}""")]
    [Arguments("""{"attribution":{"commit":""}}""", "commit", null, "{}")]
    [Arguments("""{"attribution":{"commit":"","pr":"By me","new":1}}""", "commit", null, """{"attribution":{"pr":"By me","new":1}}""")]
    [Arguments("""{"attribution":{"pr":"By me"}}""", "commit", "\"\"", """{"attribution":{"pr":"By me","commit":""}}""")]
    [Arguments("""{"attribution":{"commit":"x"}}""", "sessionUrl", "false", """{"attribution":{"commit":"x","sessionUrl":false}}""")]
    // The shorthand.
    [Arguments("""{"attribution":false,"z":1}""", "commit", null, """{"attribution":{"pr":"","sessionUrl":false},"z":1}""")]
    [Arguments("""{"attribution":false}""", "sessionUrl", "true", """{"attribution":{"commit":"","pr":"","sessionUrl":true}}""")]
    [Arguments("""{"attribution":false}""", "commit", "\"\"", """{"attribution":false}""")]
    // The deprecated setting.
    [Arguments("""{"includeCoAuthoredBy":false}""", "commit", null, """{"attribution":{"pr":""}}""")]
    [Arguments("""{"includeCoAuthoredBy":false}""", "sessionUrl", "false", """{"attribution":{"commit":"","pr":"","sessionUrl":false}}""")]
    [Arguments("""{"includeCoAuthoredBy":false,"attribution":{"commit":""}}""", "commit", null, "{}")]
    [Arguments("""{"includeCoAuthoredBy":true}""", "commit", "\"\"", """{"includeCoAuthoredBy":true,"attribution":{"commit":""}}""")]
    // Something else entirely is replaced.
    [Arguments("""{"attribution":true}""", "sessionUrl", "true", """{"attribution":{"sessionUrl":true}}""")]
    [Arguments("""{"attribution":null}""", "commit", null, "{}")]
    public async Task Edit_ChangesOnlyTheEffectOfThatPart(string before, string part, string? value, string after)
    {
        var root = JsonNode.Parse(before)!.AsObject();
        var setting = new[] { ClaudeChoiceSetting.CommitCredit, ClaudeChoiceSetting.PullRequestCredit, ClaudeChoiceSetting.SessionLink }
            .Single(s => s.Key == $"attribution.{part}");

        var changed = ClaudeAttribution.Edit(root, setting, value);

        await Assert.That(root.ToJsonString()).IsEqualTo(after);
        await Assert.That(changed).IsEqualTo(before != after);
    }
}
