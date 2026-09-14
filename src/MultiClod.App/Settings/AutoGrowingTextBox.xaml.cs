using System;
using System.Windows;
using System.Windows.Controls;

namespace MultiClod.App.Settings;

/// <summary>
/// A multi-line TextBox that grows its own height as lines are added (up to
/// <see cref="MaxVisibleLines"/>, then scrolls instead) - used for
/// AppSettings.AggregateRepositoryPatterns, one pattern per line. Single consumer today
/// (SettingsView) - not moved into a shared Controls folder unless/until something else needs it.
/// </summary>
public partial class AutoGrowingTextBox : UserControl
{
    private const int MinVisibleLines = 1;
    private const int MaxVisibleLines = 6;

    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text), typeof(string), typeof(AutoGrowingTextBox), new PropertyMetadata(string.Empty, OnTextChanged));

    public AutoGrowingTextBox()
    {
        this.InitializeComponent();
        this.UpdateHeight();
    }

    public string Text
    {
        get => (string)this.GetValue(TextProperty);
        set => this.SetValue(TextProperty, value);
    }

    /// <summary>
    /// Raised for every edit (not just external <see cref="Text"/> assignment) - SettingsView
    /// reads <see cref="Text"/> from this to persist the pattern list live, same as every other
    /// setting's own Changed event.
    /// </summary>
    public event EventHandler? TextChanged;

    private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (AutoGrowingTextBox)d;
        var newText = (string)e.NewValue;
        if (control.InnerTextBox.Text != newText)
        {
            control.InnerTextBox.Text = newText;
        }
    }

    private void OnInnerTextChanged(object sender, TextChangedEventArgs e)
    {
        this.SetCurrentValue(TextProperty, this.InnerTextBox.Text);
        this.UpdateHeight();
        this.TextChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Grows with line count rather than a fixed size, clamped to
    /// [<see cref="MinVisibleLines"/>, <see cref="MaxVisibleLines"/>] - beyond that it scrolls
    /// (VerticalScrollBarVisibility="Auto" in the XAML) instead of growing further.
    /// </summary>
    private void UpdateHeight()
    {
        var lineCount = Math.Clamp(this.InnerTextBox.Text.Split('\n').Length, MinVisibleLines, MaxVisibleLines);
        var lineHeight = this.InnerTextBox.FontSize * this.InnerTextBox.FontFamily.LineSpacing;
        this.InnerTextBox.Height = (lineHeight * lineCount) + this.InnerTextBox.Padding.Top + this.InnerTextBox.Padding.Bottom;
    }
}
