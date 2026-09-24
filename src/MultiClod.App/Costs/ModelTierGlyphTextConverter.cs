using System;
using System.Globalization;
using System.Windows.Data;

namespace MultiClod.App.Costs;

/// <summary>
/// Maps a ModelTier to its Segoe Fluent Icons/Segoe MDL2 Assets signal-bars glyph - one bar per
/// tier (Haiku=1 ... Fable=4), same font MainWindow.xaml already uses elsewhere.
/// </summary>
public sealed class ModelTierGlyphTextConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
    {
        ModelTier.Haiku => "",
        ModelTier.Sonnet => "",
        ModelTier.Opus => "",
        ModelTier.Fable => "",
        _ => string.Empty,
    };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
