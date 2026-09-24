using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace MultiClod.App.Costs;

/// <summary>
/// Picks the configured color (see ModelTierGlyphDisplaySettings) for a session's LastModelTier.
/// Bound as a 5-value MultiBinding (tier + all four tier colors, not just the relevant one) so
/// editing any color in Settings re-evaluates every visible glyph immediately, same live-push
/// mechanism as ShowGlyph elsewhere in this file's sibling converters.
/// </summary>
public sealed class ModelTierGlyphBrushConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Length != 5 || values[0] is not ModelTier tier)
        {
            return Brushes.Transparent;
        }

        var hex = tier switch
        {
            ModelTier.Haiku => values[1] as string,
            ModelTier.Sonnet => values[2] as string,
            ModelTier.Opus => values[3] as string,
            _ => values[4] as string,
        };

        if (hex is null || ColorConverter.ConvertFromString(hex) is not Color color)
        {
            return Brushes.Transparent;
        }

        return new SolidColorBrush(color);
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
