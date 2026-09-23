using System.Windows;
using MultiClod.App.Native;

namespace MultiClod.App;

/// <summary>
/// Modeless window MainWindow.OnDelete opens while `git worktree remove` runs on a background
/// thread, mirroring WorktreeCheckProgressWindow's own reason for existing - a slow removal (e.g.
/// a large worktree on a slow disk) can no longer freeze MainWindow. Unlike that window, there's no
/// per-submodule progress to report here (removal is a single opaque git process), so this only
/// ever shows an indeterminate bar until ReportFinished is called.
/// </summary>
public partial class WorktreeDeletionProgressWindow : Window
{
    public WorktreeDeletionProgressWindow(bool autoCloseDefault)
    {
        this.InitializeComponent();
        DarkTitleBar.Apply(this);
        this.AutoCloseCheckBox.IsChecked = autoCloseDefault;
    }

    // MainWindow only ever calls this after its own await resumes, which - thanks to WPF's captured
    // SynchronizationContext - is always back on this window's UI thread, so no Dispatcher.Invoke
    // is needed. Closes itself only when the checkbox is checked, regardless of success/failure -
    // a failure is always reported separately via MainWindow's own message box, so auto-closing
    // here never hides it.
    internal void ReportFinished(bool succeeded)
    {
        this.StatusText.Text = succeeded ? "Worktree deleted." : "Worktree deletion failed - see the error dialog for details.";
        this.ProgressBarControl.IsIndeterminate = false;
        this.ProgressBarControl.Value = this.ProgressBarControl.Maximum;
        this.CloseButton.IsEnabled = true;

        if (this.AutoCloseCheckBox.IsChecked == true)
        {
            this.Close();
        }
    }

    private void OnCloseClicked(object sender, RoutedEventArgs e) => this.Close();
}
