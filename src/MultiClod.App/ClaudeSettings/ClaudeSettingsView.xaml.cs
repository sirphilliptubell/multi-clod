using System.Windows;
using System.Windows.Controls;

namespace MultiClod.App.ClaudeSettings;

/// <summary>
/// Canvas page for the "Claude Settings" rail entry: edits the user-level Claude Code
/// <c>settings.json</c> one section at a time (currently just the Auto mode classifier). Call
/// <see cref="Reload"/> whenever the page is shown so it never displays stale values.
/// </summary>
internal sealed partial class ClaudeSettingsView : UserControl
{
    public ClaudeSettingsView()
    {
        this.InitializeComponent();

        var model = new AutoModeSettingsModel(new ClaudeSettingsFile());
        this.FilePathText.Text = model.FilePath;
        this.AutoModeSection.Initialize(model);
        this.AutoModeSection.StateChanged += (_, state) => this.ShowError(state.Error);
    }

    public void Reload()
    {
        this.AutoModeSection.Reload();
    }

    private void ShowError(string? error)
    {
        this.ErrorText.Text = error;
        this.ErrorBanner.Visibility = error is null ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OnReloadClick(object sender, RoutedEventArgs e)
    {
        this.Reload();
    }
}
