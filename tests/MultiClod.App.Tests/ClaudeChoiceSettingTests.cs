using MultiClod.App.ClaudeSettings;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class ClaudeChoiceSettingTests
{
    public static IEnumerable<string> FixedSettings() => Settings.Keys;

    private static readonly Dictionary<string, ClaudeChoiceSetting> Settings = new[]
    {
        ClaudeChoiceSetting.ThinkingSummaries,
        ClaudeChoiceSetting.AutoMemory,
        ClaudeChoiceSetting.AutoCompact,
        ClaudeChoiceSetting.FileCheckpoints,
        ClaudeChoiceSetting.ContinueAtUsageLimit,
        ClaudeChoiceSetting.QuestionTimeout,
        ClaudeChoiceSetting.UpdateChannel,
        ClaudeChoiceSetting.Model,
        ClaudeChoiceSetting.TranscriptView,
        ClaudeChoiceSetting.TimeFormat,
        ClaudeChoiceSetting.PromptSuggestions,
        ClaudeChoiceSetting.Tips,
        ClaudeChoiceSetting.WorkflowSize,
        ClaudeChoiceSetting.ClearContextAfterPlan,
        ClaudeChoiceSetting.SessionRecap,
        ClaudeChoiceSetting.RemoteControl,
        ClaudeChoiceSetting.BlockOutsideEdits,
    }.ToDictionary(setting => setting.Key);

    [Test]
    [MethodDataSource(nameof(FixedSettings))]
    public async Task Resolve_AbsentAndEveryKnownValue_MapToTheirChoice(string key)
    {
        var setting = Settings[key];

        await Assert.That(setting.Resolve(null)).IsSameReferenceAs(setting.Choices[0]);
        foreach (var choice in setting.Choices)
        {
            await Assert.That(setting.Resolve(choice.Json)).IsSameReferenceAs(choice);
        }
    }

    [Test]
    [MethodDataSource(nameof(FixedSettings))]
    public async Task Resolve_UnknownValue_IsShownAndKept(string key)
    {
        var choice = Settings[key].Resolve("42");

        await Assert.That(choice.Json).IsEqualTo("42");
        await Assert.That(choice.Label).IsEqualTo("42 (not recognized)");
    }

    [Test]
    public async Task Resolve_UnknownText_KeepsQuotesOnlyWhereTextIsWrong()
    {
        await Assert.That(ClaudeChoiceSetting.QuestionTimeout.Resolve("\"30m\"").Label).IsEqualTo("30m (not recognized)");
        await Assert.That(ClaudeChoiceSetting.AutoCompact.Resolve("\"true\"").Label).IsEqualTo("\"true\" (not recognized)");
    }

    [Test]
    public async Task OnOff_DefaultIsDistinctFromTheSameExplicitValue()
    {
        await Assert.That(ClaudeChoiceSetting.AutoMemory.Resolve(null).Label).IsEqualTo("Default (on)");
        await Assert.That(ClaudeChoiceSetting.AutoMemory.Resolve("true").Label).IsEqualTo("On");
        await Assert.That(ClaudeChoiceSetting.ThinkingSummaries.Resolve(null).Label).IsEqualTo("Default (off)");
    }

    [Test]
    public async Task Defaults_ThatVary_DontClaimAValue()
    {
        await Assert.That(ClaudeChoiceSetting.TranscriptView.Resolve(null).Label).IsEqualTo("Not set (Claude uses your last view)");
        await Assert.That(ClaudeChoiceSetting.WorkflowSize.Resolve(null).Label).IsEqualTo("Default (depends on your plan)");
        await Assert.That(ClaudeChoiceSetting.RemoteControl.Resolve(null).Label).IsEqualTo("Claude's default");
    }

    [Test]
    public async Task TimeFormat_Resolve()
    {
        var setting = ClaudeChoiceSetting.TimeFormat;

        await Assert.That(setting.Resolve("\"auto\"")).IsSameReferenceAs(setting.Choices[0]);
        await Assert.That(setting.Resolve("\"%H:%M\"")).IsEqualTo(new ClaudeChoice("\"%H:%M\"", "Custom format: %H:%M"));
        await Assert.That(setting.Resolve("\"HH:mm\"").Label).IsEqualTo("HH:mm (not recognized)");
    }

    [Test]
    public async Task BlockOutsideEdits_FalseIsTheDefault()
    {
        var setting = ClaudeChoiceSetting.BlockOutsideEdits;

        await Assert.That(setting.Resolve("false")).IsSameReferenceAs(setting.Choices[0]);
        await Assert.That(string.Join("|", setting.Choices.Select(c => c.Label))).IsEqualTo("Default (off)|On");
    }

    [Test]
    public async Task OutputStyle_ListsBuiltInThenPersonalStylesOnce()
    {
        var setting = ClaudeChoiceSetting.OutputStyle(["Concise", "Diagrams first", "default"]);

        await Assert.That(string.Join("|", setting.Choices.Select(c => c.Label)))
            .IsEqualTo("Default|Proactive|Concise|Explanatory|Learning|Diagrams first");
        await Assert.That(setting.Choices[^1].Json).IsEqualTo("\"Diagrams first\"");
    }

    [Test]
    public async Task OutputStyle_Resolve()
    {
        var setting = ClaudeChoiceSetting.OutputStyle([]);

        await Assert.That(setting.Resolve("\"default\"")).IsSameReferenceAs(setting.Choices[0]);
        await Assert.That(setting.Resolve("\"my-plugin:Terse\"")).IsEqualTo(new ClaudeChoice("\"my-plugin:Terse\"", "my-plugin:Terse"));
        await Assert.That(setting.Resolve("true").Label).IsEqualTo("true (not recognized)");
    }
}
