using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MultiClod.App.Settings;

/// <summary>
/// A row of small clickable preset color swatches (no native/custom color dialog - see the
/// approved plan) - used four times in SettingsView, once per ModelTier. Swatches are built once in
/// the constructor since PresetColorsHex is fixed; only the selection highlight ever changes.
/// </summary>
public partial class ColorSwatchPicker : UserControl
{
    // A mix of the app's existing accent hexes (CategoryToBrushConverter) and a few extras, wide
    // enough to cover reasonable choices for all four model tiers without a full picker.
    public static readonly IReadOnlyList<string> PresetColorsHex =
    [
        "#3FB950", // green
        "#2EA043", // dark green
        "#D9A93A", // yellow
        "#D08B2C", // orange
        "#E5484D", // red
        "#DA7756", // coral
        "#3A96DD", // blue
        "#9B8AC4", // purple
        "#DB61A2", // pink
        "#39C5CF", // teal
        "#A5754A", // brown
        "#8A8A8A", // gray
    ];

    public static readonly DependencyProperty SelectedHexProperty =
        DependencyProperty.Register(nameof(SelectedHex), typeof(string), typeof(ColorSwatchPicker),
            new PropertyMetadata(null, OnSelectedHexChanged));

    private readonly List<Border> swatches = new();

    public ColorSwatchPicker()
    {
        this.InitializeComponent();

        foreach (var hex in PresetColorsHex)
        {
            var swatch = new Border
            {
                Width = 18,
                Height = 18,
                Margin = new Thickness(0, 0, 6, 6),
                CornerRadius = new CornerRadius(2),
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)),
                BorderBrush = Brushes.Transparent,
                BorderThickness = new Thickness(2),
                Cursor = Cursors.Hand,
                Tag = hex,
            };
            swatch.MouseLeftButtonUp += this.OnSwatchClicked;
            this.swatches.Add(swatch);
            this.SwatchPanel.Children.Add(swatch);
        }
    }

    /// <summary>
    /// Raised only when the user actually clicks a swatch - never from LoadSettings programmatically
    /// setting <see cref="SelectedHex"/>, so SettingsView's usual suppressChangeEvents guard doesn't
    /// need to cover this control specially.
    /// </summary>
    public event EventHandler<string>? SwatchClicked;

    public string? SelectedHex
    {
        get => (string?)this.GetValue(SelectedHexProperty);
        set => this.SetValue(SelectedHexProperty, value);
    }

    private void OnSwatchClicked(object sender, MouseButtonEventArgs e)
    {
        var hex = (string)((Border)sender).Tag;
        this.SelectedHex = hex;
        this.SwatchClicked?.Invoke(this, hex);
    }

    private static void OnSelectedHexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((ColorSwatchPicker)d).UpdateHighlight();

    private void UpdateHighlight()
    {
        foreach (var swatch in this.swatches)
        {
            var isSelected = string.Equals((string)swatch.Tag, this.SelectedHex, StringComparison.OrdinalIgnoreCase);
            swatch.BorderBrush = isSelected ? Brushes.White : Brushes.Transparent;
        }
    }
}
