using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MultiClod.App.Costs;

/// <summary>
/// Visible only once a session's LastModelTier is known and at or above
/// ModelTierGlyphDisplaySettings.MinimumTierToShow - e.g. a default minimum of Opus keeps
/// Haiku/Sonnet sessions glyph-free. Copy of Git\WorktreeGlyphVisibilityConverter's pattern.
/// </summary>
public sealed class ModelTierGlyphVisibilityConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture) =>
        values.Length == 2 && values[0] is ModelTier tier && values[1] is ModelTier minimum && tier >= minimum
            ? Visibility.Visible
            : Visibility.Collapsed;

    public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
