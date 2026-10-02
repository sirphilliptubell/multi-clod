using System.Runtime.InteropServices;
using System.Windows;
using MultiClod.App.Native;

namespace MultiClod.App.Deeplink;

/// <summary>
/// Explains why a clicked link could not be acted on. When the link's action was recognized but
/// its parameters were wrong, also shows a corrected example URL with a button that copies it.
/// </summary>
public partial class UrlLinkErrorWindow : Window
{
    private readonly string? exampleUrl;

    public UrlLinkErrorWindow(string reason, string? exampleUrl)
    {
        this.InitializeComponent();
        DarkTitleBar.Apply(this);

        this.exampleUrl = exampleUrl;
        this.ReasonText.Text = reason;

        if (exampleUrl is not null)
        {
            this.ExampleBox.Text = exampleUrl;
            this.ExamplePanel.Visibility = Visibility.Visible;
        }
    }

    private void OnCopyClick(object sender, RoutedEventArgs e)
    {
        if (this.exampleUrl is null)
        {
            return;
        }

        try
        {
            Clipboard.SetText(this.exampleUrl);
            this.CopyButton.Content = "Copied";
        }
        catch (ExternalException)
        {
            // Another process briefly owns the clipboard (CLIPBRD_E_CANT_OPEN) - the example is
            // selectable in the box above, so the user can still copy it by hand.
            this.CopyButton.Content = "Couldn't copy - select the text instead";
        }
    }
}
