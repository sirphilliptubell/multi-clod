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
    private readonly bool isClean;

    // Whether StatusText's own line should read as blocking - deliberately narrower than isClean
    // (which also folds in unpushed-commits/submodule state, each already shown in their own
    // section) so an Aggregate Repository's forgiven ref-only bump always reads as informational,
    // never as an error, regardless of what else is or isn't blocking deletion.
    private readonly bool ownStatusIsBlocking;

    // Internal (not public, unlike the class itself) since its WorkingTreeStatus parameter is
    // internal - CS0051 would otherwise reject a public constructor exposing a less-accessible
    // type. MainWindow is the only caller and lives in this same assembly either way.
    internal WorktreeDeletionDialog(
        string worktreePath,
        WorkingTreeStatus status,
        bool isClean,
        bool isAggregateRepository,
        bool deleteWorktreeDefault,
        bool requireCleanDefault)
    {
        this.InitializeComponent();
        DarkTitleBar.Apply(this);

        this.worktreePath = worktreePath;
        this.isClean = isClean;

        // The exact same "which dirty flavor counts" choice WorktreeRemovalModel.IsClean makes for
        // its own-dirty component - kept in sync with that rather than re-deriving isClean's
        // meaning here.
        var ownDirty = isAggregateRepository ? status.IsDirtyIgnoringSubmoduleRefs : status.IsDirty;
        this.ownStatusIsBlocking = ownDirty;

        this.PathText.Text = worktreePath;

        // Third state - an Aggregate Repository (see LEXICON.md) whose only reason for looking
        // dirty is a submodule pointer bump reads as informational, not an error, since it's never
        // actually blocking (see WorktreeRemovalModel.IsClean). Every other combination keeps the
        // original two-state wording.
        this.StatusText.Text =
            isAggregateRepository && status.IsDirty && !status.IsDirtyIgnoringSubmoduleRefs
                ? "Only submodule references changed - ignored (Aggregate Repository)."
                : status.IsDirty
                    ? "This worktree itself has uncommitted changes."
                    : "This worktree itself has no pending changes.";

        if (status.HasUnpushedCommits)
        {
            this.UnpushedCommitsText.Visibility = Visibility.Visible;
        }

        if (status.DirtySubmodulePaths.Count > 0)
        {
            this.DirtySubmodulesSection.Visibility = Visibility.Visible;
            this.DirtySubmodulesList.ItemsSource = status.DirtySubmodulePaths;
        }

        if (status.UnpushedSubmodulePaths.Count > 0)
        {
            this.UnpushedSubmodulesSection.Visibility = Visibility.Visible;
            this.UnpushedSubmodulesList.ItemsSource = status.UnpushedSubmodulePaths;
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

        // Dirty/unpushed rows read as blocking (error-colored) while RequireCleanCheckBox is
        // checked, or as merely informational (muted) once it's unchecked and no longer stands in
        // the way.
        var dirtyBrush = (Brush)this.FindResource(requireCleanChecked ? "Theme.Brush.Error" : "Theme.Brush.SecondaryForeground");
        this.StatusText.Foreground = this.ownStatusIsBlocking
            ? dirtyBrush
            : (Brush)this.FindResource("Theme.Brush.SecondaryForeground");
        this.UnpushedCommitsText.Foreground = dirtyBrush;
        this.DirtySubmodulesList.SetValue(TextElement.ForegroundProperty, dirtyBrush);
        this.DirtySubmodulesHeader.Foreground = dirtyBrush;
        this.UnpushedSubmodulesList.SetValue(TextElement.ForegroundProperty, dirtyBrush);
        this.UnpushedSubmodulesHeader.Foreground = dirtyBrush;

        this.OkButton.IsEnabled = !(deleteChecked && requireCleanChecked && !this.isClean);
    }
}
