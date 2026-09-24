namespace MultiClod.App.Costs;

/// <summary>
/// The four model tiers the session tree's model tier glyph (see ModelTierGlyph) distinguishes.
/// Ordered by increasing complexity/cost - both the glyph's bar count and
/// ModelTierGlyphDisplaySettings.MinimumTierToShow rely on plain ordinal comparison of this order.
/// </summary>
public enum ModelTier
{
    Haiku,
    Sonnet,
    Opus,
    Fable,
}
