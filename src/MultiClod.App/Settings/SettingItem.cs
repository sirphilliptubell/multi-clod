using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace MultiClod.App.Settings;

/// <summary>
/// One setting on a settings page: its title and explanation around whatever controls it needs.
/// SettingsPageLayout shows and hides these, and finds them by the text they contain. Like the
/// other parts of that layout it's a templated control (see Themes/generic.xaml) and not a
/// UserControl, because WPF doesn't allow naming elements placed inside one of those.
/// </summary>
public class SettingItem : ContentControl
{
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(SettingItem), new PropertyMetadata(string.Empty, OnTitleChanged));

    public static readonly DependencyProperty DescriptionProperty =
        DependencyProperty.Register(nameof(Description), typeof(string), typeof(SettingItem), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty IsInlineProperty =
        DependencyProperty.Register(nameof(IsInline), typeof(bool), typeof(SettingItem), new PropertyMetadata(false));

    static SettingItem()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(SettingItem), new FrameworkPropertyMetadata(typeof(SettingItem)));
    }

    public string Title
    {
        get => (string)this.GetValue(TitleProperty);
        set => this.SetValue(TitleProperty, value);
    }

    public string Description
    {
        get => (string)this.GetValue(DescriptionProperty);
        set => this.SetValue(DescriptionProperty, value);
    }

    /// <summary>Puts the title beside the content instead of above it, for toggles.</summary>
    public bool IsInline
    {
        get => (bool)this.GetValue(IsInlineProperty);
        set => this.SetValue(IsInlineProperty, value);
    }

    /// <summary>The x:Name of the setting that has to be on for this one to be available.</summary>
    public string? DependsOn { get; set; }

    /// <summary>Extra text to be found by, beyond what the setting shows.</summary>
    public string? Keywords { get; set; }

    /// <summary>The control the title is the name of, if it's clear which one that is.</summary>
    protected virtual Control? TitledControl => this.Content is ToggleButton or ComboBox ? (Control)this.Content : null;

    /// <summary>Everything a search looks at: title, explanation, keywords, and the texts and options in the content.</summary>
    internal string GetSearchText()
    {
        var texts = new List<string?> { this.Title, this.Description, this.Keywords };
        AddTexts(this.Content, texts);
        return string.Join('\n', texts);
    }

    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        this.NameContent();
    }

    private static void OnTitleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((SettingItem)d).NameContent();

    private static void AddTexts(object? element, List<string?> texts)
    {
        switch (element)
        {
            case UIElement { Visibility: not Visibility.Visible }:

            // A text field's own texts are about how to use it, not about the setting.
            case UserControl:
            case Button:
                return;
            case TextBlock text:
                texts.Add(text.Text);
                return;
            case ContentControl { Content: string content }:
                texts.Add(content);
                return;
            case DependencyObject parent:
                foreach (var child in LogicalTreeHelper.GetChildren(parent))
                {
                    AddTexts(child, texts);
                }

                return;
        }
    }

    // For screen readers, which can't tell that the title belongs to the control.
    private void NameContent()
    {
        if (this.TitledControl is { } control)
        {
            AutomationProperties.SetName(control, this.Title);
        }
    }
}
