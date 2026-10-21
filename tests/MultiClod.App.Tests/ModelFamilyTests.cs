using MultiClod.App.Costs;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class ModelFamilyTests
{
    [Test]
    [Arguments("claude-opus-4-8", "Opus")]
    [Arguments("claude-opus-4-5-20251101", "Opus")]
    [Arguments("claude-3-5-haiku-20241022", "Haiku")]
    [Arguments("claude-sonnet-5", "Sonnet")]
    [Arguments("claude-fable-5", "Fable")]
    public async Task FromSlug_DropsVersionsAndDates(string slug, string expected)
    {
        await Assert.That(ModelFamily.FromSlug(slug)).IsEqualTo(expected);
    }
}
