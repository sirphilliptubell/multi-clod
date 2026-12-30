using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace MultiClod.App.Settings;

/// <summary>A titled group of <see cref="SettingItem"/>s, listed as one entry by SettingsPageLayout.</summary>
public class SettingsCategory : ItemsControl
{
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(SettingsCategory), new PropertyMetadata(string.Empty));

    static SettingsCategory()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(SettingsCategory), new FrameworkPropertyMetadata(typeof(SettingsCategory)));
    }

    public string Title
    {
        get => (string)this.GetValue(TitleProperty);
        set => this.SetValue(TitleProperty, value);
    }

    // The one for an ItemsControl only reports its items, which would keep the rest of the
    // template from screen readers.
    protected override AutomationPeer OnCreateAutomationPeer() => new FrameworkElementAutomationPeer(this);
}
