using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using MultiClod.App.Git;
using MultiClod.App.Native;

namespace MultiClod.App;

/// <summary>
/// Shown by MainWindow.OnDelete when the session being deleted lives in a linked worktree (and the
/// auto-delete-clean fast path didn't already handle it silently - see AppSettings.
/// AutoDeleteCleanWorktrees) - lets the user inspect it (path, dirty/submodule status, "Open in
/// Explorer") before deciding whether to also remove it from disk, rather than silently orphaning
/// it the way a plain session delete always has.
/// </summary>
public partial class WorktreeDeletionDialog : Window
{
    private readonly string worktreePath;
    private readonly bool isDirty;

    // Internal (not public, unlike the class itself) since its WorkingTreeStatus parameter is
    // internal - CS0051 would otherwise reject a public constructor exposing a less-accessible
    // type. MainWindow is the only caller and lives in this same assembly either way.
    internal WorktreeDeletionDialog(string worktreePath, WorkingTreeStatus status, bool deleteWorktreeDefault, bool requireCleanDefault)
    {
        this.InitializeComponent();
        DarkTitleBar.Apply(this);

        this.worktreePath = worktreePath;
        this.isDirty = status.IsDirty || status.DirtySubmodulePaths.Count > 0;

        this.PathText.Text = worktreePath;
        this.StatusText.Text = status.IsDirty
            ? "This worktree itself has uncommitted changes."
            : "This worktree itself has no pending changes.";

        if (status.DirtySubmodulePaths.Count > 0)
        {
            this.DirtySubmodulesSection.Visibility = Visibility.Visible;
            this.DirtySubmodulesList.ItemsSource = status.DirtySubmodulePaths;
        }

        this.DeleteWorktreeCheckBox.IsChecked = deleteWorktreeDefault;
        this.RequireCleanCheckBox.IsChecked = requireCleanDefault;
        this.UpdateGateState();
    }

    /// <summary>
    /// Only meaningful once ShowDialog() has returned true - MainWindow.OnDelete reads this to
    /// decide whether to call WorktreeRemovalModel.TryRemove after the session node itself is gone.
    /// </summary>
    public bool DeleteWorktree => this.DeleteWorktreeCheckBox.IsChecked == true;

    private void OnOpenExplorerClick(object sender, RoutedEventArgs e) => WindowsExplorer.OpenFolder(this.worktreePath);

    private void OnRowOpenExplorerClick(object sender, RoutedEventArgs e)
    {
        if (((Button)sender).Tag is string relativePath)
        {
            WindowsExplorer.OpenFolder(System.IO.Path.Combine(this.worktreePath, relativePath));
        }
    }

    private void OnDeleteWorktreeCheckedChanged(object sender, RoutedEventArgs e) => this.UpdateGateState();

    private void OnRequireCleanCheckedChanged(object sender, RoutedEventArgs e) => this.UpdateGateState();

    private void OnOkClick(object sender, RoutedEventArgs e) => this.DialogResult = true;

    /// <summary>
    /// Reveals/hides DeleteWorktreeDetails under DeleteWorktreeCheckBox (mirroring
    /// AddSessionDialog's WorktreeControls/WorktreeCheckBox pattern), and enforces "require clean"
    /// as an actual gate on OkButton - rather than silently skipping the worktree removal or
    /// auto-unchecking DeleteWorktreeCheckBox - so nothing happens without the user explicitly
    /// resolving the conflict (uncheck either checkbox, or Cancel).
    /// </summary>
    private void UpdateGateState()
    {
        var deleteChecked = this.DeleteWorktreeCheckBox.IsChecked == true;
        var requireCleanChecked = this.RequireCleanCheckBox.IsChecked == true;

        this.DeleteWorktreeDetails.Visibility = deleteChecked ? Visibility.Visible : Visibility.Collapsed;

        // Dirty rows read as blocking (error-colored) while RequireCleanCheckBox is checked, or as
        // merely informational (muted) once it's unchecked and no longer stands in the way.
        var dirtyBrush = (Brush)this.FindResource(requireCleanChecked ? "Theme.Brush.Error" : "Theme.Brush.SecondaryForeground");
        this.StatusText.Foreground = this.isDirty
            ? dirtyBrush
            : (Brush)this.FindResource("Theme.Brush.SecondaryForeground");
        this.DirtySubmodulesList.SetValue(TextElement.ForegroundProperty, dirtyBrush);
        this.DirtySubmodulesHeader.Foreground = dirtyBrush;

        this.OkButton.IsEnabled = !(deleteChecked && requireCleanChecked && this.isDirty);
    }
}
