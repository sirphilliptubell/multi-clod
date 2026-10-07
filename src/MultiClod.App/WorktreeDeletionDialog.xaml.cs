using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using MultiClod.App.Git;
using MultiClod.App.Native;
using MultiClod.Git.Operations;
using MultiClod.Git.Tortoise;

namespace MultiClod.App;

/// <summary>
/// Shown by MainWindow.OnDelete when the session being deleted lives in a linked worktree (and the
/// auto-delete-clean fast path didn't already handle it silently - see AppSettings.
/// AutoDeleteCleanWorktrees) - lets the user inspect it (path, dirty/submodule status, "Open in
/// Explorer", and - when TortoiseGit is installed - "Diff") before deciding whether to also remove
/// it from disk, rather than silently orphaning it the way a plain session delete always has.
/// </summary>
public partial class WorktreeDeletionDialog : Window
{
    private readonly string worktreePath;
    private readonly ITortoiseGitDiff tortoiseGitDiff;
    private bool isClean;

    /// <summary>
    /// Whether the Diff buttons (next to every Open in Explorer button here) should show at all -
    /// exposed as a real property, rather than toggling each button's Visibility imperatively like
    /// ApplyStatus does elsewhere, because DirtySubmodulesList's Diff buttons are generated per-row
    /// from its DataTemplate and so have no code-behind name to reach into; XAML binds to this via
    /// RelativeSource instead. Resolved once by the caller (a constructor can't await the locator)
    /// rather than per-click, since a TortoiseGit install/uninstall mid-dialog is not a case worth
    /// handling.
    /// </summary>
    internal bool TortoiseGitInstalled { get; }

    // Whether StatusText's own line should read as blocking - deliberately narrower than isClean
    // (which also folds in unpushed-commits/submodule state, each already shown in their own
    // section) so an Aggregate Repository's forgiven ref-only bump always reads as informational,
    // never as an error, regardless of what else is or isn't blocking deletion.
    private bool ownStatusIsBlocking;

    // Whether any other session (elsewhere in the tree) currently has a live process running
    // against this same worktree path - see ApplyStatus. Blocks DeleteWorktreeCheckBox outright,
    // independent of the dirty/clean gate above: a live process there can hold file handles no
    // amount of "require clean" checking would catch.
    private bool hasOtherRunningSessions;

    /// <summary>
    /// Raised when the user clicks Refresh - MainWindow re-runs WorktreeRemovalModel.Check (plus
    /// its own other-running-sessions scan) and feeds the result back via ApplyStatus, letting the
    /// user pick up a cleanup or a closed session without having to reopen this dialog.
    /// </summary>
    public event EventHandler? RefreshRequested;

    internal WorktreeDeletionDialog(
        string worktreePath,
        WorkingTreeStatus status,
        bool isClean,
        bool isAggregateRepository,
        IReadOnlyList<string> otherRunningSessionPaths,
        bool deleteWorktreeDefault,
        bool requireCleanDefault,
        bool tortoiseGitInstalled,
        ITortoiseGitDiff tortoiseGitDiff)
    {
        this.TortoiseGitInstalled = tortoiseGitInstalled;
        this.tortoiseGitDiff = tortoiseGitDiff;

        this.InitializeComponent();
        DarkTitleBar.Apply(this);

        this.worktreePath = worktreePath;
        this.PathText.Text = worktreePath;

        this.DeleteWorktreeCheckBox.IsChecked = deleteWorktreeDefault;
        this.RequireCleanCheckBox.IsChecked = requireCleanDefault;

        this.ApplyStatus(status, isClean, isAggregateRepository, otherRunningSessionPaths);
    }

    /// <summary>
    /// (Re-)populates every status-derived part of the dialog - everything except the two
    /// checkboxes' own checked state, which only the user (or the constructor's defaults) should
    /// ever change. Used both by the constructor and by OnRefreshClick's MainWindow-driven
    /// re-check, so a Refresh never resets DeleteWorktreeCheckBox/RequireCleanCheckBox out from
    /// under whatever the user already chose.
    /// </summary>
    internal void ApplyStatus(
        WorkingTreeStatus status,
        bool isClean,
        bool isAggregateRepository,
        IReadOnlyList<string> otherRunningSessionPaths)
    {
        this.isClean = isClean;

        // The exact same "which dirty flavor counts" choice WorktreeRemovalModel.IsClean makes for
        // its own-dirty component - kept in sync with that rather than re-deriving isClean's
        // meaning here.
        var ownDirty = isAggregateRepository ? status.IsDirtyIgnoringSubmoduleRefs : status.IsDirty;
        this.ownStatusIsBlocking = ownDirty;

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

        this.UnpushedCommitsText.Visibility = status.HasUnpushedCommits ? Visibility.Visible : Visibility.Collapsed;

        this.DirtySubmodulesSection.Visibility = status.DirtySubmodulePaths.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        this.DirtySubmodulesList.ItemsSource = status.DirtySubmodulePaths;

        this.UnpushedSubmodulesSection.Visibility = status.UnpushedSubmodulePaths.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        this.UnpushedSubmodulesList.ItemsSource = status.UnpushedSubmodulePaths;

        this.hasOtherRunningSessions = otherRunningSessionPaths.Count > 0;
        this.OtherRunningSessionsSection.Visibility = this.hasOtherRunningSessions ? Visibility.Visible : Visibility.Collapsed;
        this.OtherRunningSessionsList.ItemsSource = otherRunningSessionPaths;

        // Unconditional, not just "while blocking" - a stale checked box left over from before a
        // Refresh discovered a newly-started other session must not survive it.
        if (this.hasOtherRunningSessions)
        {
            this.DeleteWorktreeCheckBox.IsChecked = false;
        }

        this.DeleteWorktreeCheckBox.IsEnabled = !this.hasOtherRunningSessions;

        this.UpdateGateState();
    }

    /// <summary>
    /// Disables Refresh and swaps its label for the duration of MainWindow's re-check, mirroring
    /// WorktreeCheckProgressWindow's own "this is running" affordance - re-clicking Refresh mid-
    /// check would otherwise start a second redundant background check.
    /// </summary>
    internal void BeginRefresh()
    {
        this.RefreshButton.IsEnabled = false;
        this.RefreshButton.Content = "Refreshing...";
    }

    internal void EndRefresh()
    {
        this.RefreshButton.IsEnabled = true;
        this.RefreshButton.Content = "Refresh";
    }

    /// <summary>
    /// Only meaningful once ShowDialog() has returned true - MainWindow.OnDelete reads this to
    /// decide whether to call WorktreeRemovalModel.TryRemove after the session node itself is gone.
    /// </summary>
    public bool DeleteWorktree => !this.sessionOnly && this.DeleteWorktreeCheckBox.IsChecked == true;

    private void OnOpenExplorerClick(object sender, RoutedEventArgs e) => WindowsExplorer.OpenFolder(this.worktreePath);

    private void OnRowOpenExplorerClick(object sender, RoutedEventArgs e)
    {
        if (((Button)sender).Tag is string relativePath)
        {
            WindowsExplorer.OpenFolder(System.IO.Path.Combine(this.worktreePath, relativePath));
        }
    }

    // async void: a click handler is the event boundary. DiffAsync returns as soon as the viewer is
    // launched (it never waits for TortoiseGit to close), so this doesn't hold the dialog up.
    private async void OnDiffClick(object sender, RoutedEventArgs e) =>
        await this.tortoiseGitDiff.DiffAsync(this.worktreePath, null, default);

    private async void OnRowDiffClick(object sender, RoutedEventArgs e)
    {
        if (((Button)sender).Tag is string relativePath)
        {
            await this.tortoiseGitDiff.DiffAsync(System.IO.Path.Combine(this.worktreePath, relativePath), null, default);
        }
    }

    private void OnDeleteWorktreeCheckedChanged(object sender, RoutedEventArgs e) => this.UpdateGateState();

    private void OnRequireCleanCheckedChanged(object sender, RoutedEventArgs e) => this.UpdateGateState();

    // Whether the user chose "Delete Session Only" - overrides DeleteWorktreeCheckBox (which may be
    // checked by default via AppSettings.DeleteWorktreesOnSessionDelete) so the worktree is kept
    // without having to untick anything first.
    private bool sessionOnly;

    private void OnDeleteSessionOnlyClick(object sender, RoutedEventArgs e)
    {
        this.sessionOnly = true;
        this.DialogResult = true;
    }

    private void OnOkClick(object sender, RoutedEventArgs e) => this.DialogResult = true;

    private void OnRefreshClick(object sender, RoutedEventArgs e) => this.RefreshRequested?.Invoke(this, EventArgs.Empty);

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
