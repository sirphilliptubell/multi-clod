using System;

namespace MultiClod.App.Costs;

/// <summary>
/// Classifies a raw model slug (e.g. "claude-sonnet-4-5-20250929") into a ModelTier by substring,
/// since a slug is never just "sonnet" - it always carries a version/date suffix. Shared by
/// CostModelShapeAssigner (chart marker shapes) and the session tree's model tier glyph, so the
/// four keyword lists only exist once.
/// </summary>
internal static class ModelTierClassifier
{
    public static ModelTier? TryClassify(string? modelSlug)
    {
        if (string.IsNullOrEmpty(modelSlug))
        {
            return null;
        }

        // Checked most-expensive-first since a future slug could in principle mention more than one
        // family name - fable/mythos should win that tie-break.
        if (modelSlug.Contains("fable", StringComparison.OrdinalIgnoreCase) || modelSlug.Contains("mythos", StringComparison.OrdinalIgnoreCase))
        {
            return ModelTier.Fable;
        }

        if (modelSlug.Contains("opus", StringComparison.OrdinalIgnoreCase))
        {
            return ModelTier.Opus;
        }

        if (modelSlug.Contains("sonnet", StringComparison.OrdinalIgnoreCase))
        {
            return ModelTier.Sonnet;
        }

        if (modelSlug.Contains("haiku", StringComparison.OrdinalIgnoreCase))
        {
            return ModelTier.Haiku;
        }

        return null;
    }
}
