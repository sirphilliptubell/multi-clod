namespace MultiClod.App.Costs;

/// <summary>
/// Collapses a model slug to its family name, ignoring version numbers and snapshot dates
/// ("claude-opus-4-8" and "claude-opus-4-5-20251101" are both "Opus").
/// </summary>
internal static class ModelFamily
{
    public static string FromSlug(string modelSlug)
    {
        var segments = modelSlug.Split('-', StringSplitOptions.RemoveEmptyEntries);
        var family = segments
            .Where(s => !s.Equals("claude", StringComparison.OrdinalIgnoreCase) && !s.All(char.IsDigit))
            .FirstOrDefault() ?? modelSlug;

        return family.Length == 0 ? family : char.ToUpperInvariant(family[0]) + family[1..].ToLowerInvariant();
    }
}
