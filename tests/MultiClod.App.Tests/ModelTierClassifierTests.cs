using MultiClod.App.Costs;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class ModelTierClassifierTests
{
    [Test]
    [Arguments("claude-haiku-4-5-20251001", ModelTier.Haiku)]
    [Arguments("claude-3-5-haiku-20241022", ModelTier.Haiku)]
    [Arguments("claude-sonnet-5", ModelTier.Sonnet)]
    [Arguments("claude-sonnet-4-5-20250929", ModelTier.Sonnet)]
    [Arguments("claude-opus-4-8", ModelTier.Opus)]
    [Arguments("claude-opus-4-1-20250805", ModelTier.Opus)]
    [Arguments("claude-fable-5-1", ModelTier.Fable)]
    [Arguments("claude-mythos-5", ModelTier.Fable)]
    public async Task TryClassify_RecognizedSlug_ReturnsExpectedTier(string modelSlug, ModelTier expected)
    {
        await Assert.That(ModelTierClassifier.TryClassify(modelSlug)).IsEqualTo(expected);
    }

    [Test]
    [Arguments("definitely-not-a-real-model")]
    [Arguments("")]
    [Arguments(null)]
    public async Task TryClassify_UnrecognizedOrEmptySlug_ReturnsNull(string? modelSlug)
    {
        await Assert.That(ModelTierClassifier.TryClassify(modelSlug)).IsNull();
    }
}
