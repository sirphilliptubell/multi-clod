using System.Windows;
using MultiClod.App.Native;

namespace MultiClod.App.Provisioning;

/// <summary>
/// Live-tails one provisioning log (see ProvisioningLogTailer) - the "status window" shown
/// automatically right after AddSessionDialog closes, and also what a Provisioning/warning tree
/// node's click/context-menu action reopens later. Deliberately knows nothing about
/// SessionProvisioningService or the job it's watching: closing this window only ever stops
/// tailing, never cancels anything - MainWindow owns deciding when to open/close/reuse it (see
/// ProvisioningLogWindowRegistry), this class only owns rendering whatever the file says.
/// </summary>
public partial class ProvisioningLogWindow : Window
{
    private readonly ProvisioningLogTailer tailer;

    public ProvisioningLogWindow(string sessionName, string logPath)
    {
        this.InitializeComponent();
        DarkTitleBar.Apply(this);
        this.Title = $"Provisioning: {sessionName}";

        this.tailer = new ProvisioningLogTailer(logPath);
        this.tailer.LinesAvailable += this.OnLinesAvailable;
        this.Closed += (_, _) => this.tailer.Dispose();
    }

    public void ShowInProgress()
    {
        this.StatusText.Text = "Provisioning in progress (creating worktree / checking out submodules)...";
    }

    // Auto-close on success - see MainWindow's SessionProvisioningService.Completed handler, the
    // only caller. Left un-closed by ShowFailed below so a failure stays visible in place if this
    // window happened to still be open when it occurred.
    public void ShowSucceededAndClose()
    {
        this.StatusText.Text = "Provisioning succeeded.";
        this.Close();
    }

    public void ShowFailed(string reason)
    {
        this.StatusText.Text = $"Provisioning failed: {reason}";
    }

    private void OnLinesAvailable(IReadOnlyList<string> lines)
    {
        this.Dispatcher.Invoke(() =>
        {
            foreach (var line in lines)
            {
                this.OutputBox.AppendText(line + Environment.NewLine);
            }

            this.OutputBox.ScrollToEnd();
        });
    }

    private void OnCloseClicked(object sender, RoutedEventArgs e) => this.Close();
}
