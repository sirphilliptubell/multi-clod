using System.Windows;
using MultiClod.App.Native;

namespace MultiClod.App.Deeplink;

/// <summary>
/// Asks whether to fetch a deeplink's source, before anything is contacted or read. ShowDialog
/// returns true only if the user chose Open - Enter, Escape and closing the window all decline.
/// </summary>
public partial class DeeplinkTrustDialog : Window
{
    internal DeeplinkTrustDialog(DeeplinkSource source, DeeplinkSource? redirectedFrom)
    {
        this.InitializeComponent();
        DarkTitleBar.Apply(this);

        this.AddressBox.Text = DeeplinkSource.ToDisplayText(source.Address);
        this.ReasonText.Text = (source.Server, redirectedFrom?.Server) switch
        {
            (null, _) => "A link wants to open this file from your computer as a session log:",
            (_, { } from) => $"The download from {from} continues on a different server:",
            _ => "A link wants to open a session log from this server:",
        };

        this.ServerText.Text = source.Server?.ToString();
        SetVisible(this.ServerText, source.Server is not null);
        SetVisible(this.AddressLabel, source.Server is not null);
        SetVisible(this.NetworkShareWarning, source.Kind == DeeplinkSourceKind.NetworkShare);
        SetVisible(this.AlwaysTrustSection, source.Server is not null);

        this.Loaded += (_, _) => this.CancelButton.Focus();
    }

    /// <summary>Only meaningful once ShowDialog() has returned true.</summary>
    internal bool AlwaysTrust => this.AlwaysTrustCheckBox.IsChecked == true;

    private static void SetVisible(UIElement element, bool visible) =>
        element.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;

    private void OnOpenClick(object sender, RoutedEventArgs e) => this.DialogResult = true;
}
