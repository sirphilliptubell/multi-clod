using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MultiClod.App.Git;

/// <summary>
/// AND's "is this session actually a linked worktree" (SessionNodeViewModel.IsWorktree) with the
/// app-wide WorktreeGlyphDisplaySettings.Instance.ShowGlyph flag - both must be true for the glyph
/// to show. Mirrors Costs\CostVisibilityConverter's split for the same reason: toggling the setting
/// shouldn't require every already-materialized SessionNodeViewModel to individually observe and
/// re-raise PropertyChanged.
/// </summary>
public sealed class WorktreeGlyphVisibilityConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture) =>
        values.Length == 2 && values[0] is true && values[1] is true
            ? Visibility.Visible
            : Visibility.Collapsed;

    public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
