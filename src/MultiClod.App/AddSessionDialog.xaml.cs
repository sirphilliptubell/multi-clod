using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Microsoft.Win32;
using MultiClod.App.Extensions;
using MultiClod.App.Git;
using MultiClod.App.Native;
using MultiClod.App.Provisioning;

namespace MultiClod.App;

/// <summary>
/// Replaces the old name-prompt-then-folder-picker wizard (RenameDialog + OpenFolderDialog in
/// sequence) with a single form: session name, folder (pre-filled with a caller-supplied
/// default), and - only when that folder is actually inside a git repository - an optional
/// "create a git worktree" branch to base a new branch/worktree on instead of using the folder
/// directly.
/// </summary>
public partial class AddSessionDialog : Window
{
    private readonly bool useWorktreeByDefault;
    private readonly bool checkoutSubmodulesByDefault;
    private readonly bool checkoutSubmodulesRecursivelyByDefault;

    // Null when AppSettings.UseWorktreeRootFolder is off - see MainWindow.OnAddSession, which
    // collapses the two settings into this single already-resolved value before constructing this
    // dialog, so it stays agnostic of the toggle/path split.
    private readonly string? worktreeRootFolder;

    // True until the user types into NameBox themselves - see OnNameTextChanged. Keeps the name
    // field in sync with whichever folder is currently chosen (matching the old wizard's
    // auto-name-from-folder behavior) without ever overwriting something the user actually typed.
    private bool nameIsAutoFilled = true;
    private bool suppressNameTextChanged;

    // Mirrors nameIsAutoFilled/suppressNameTextChanged for WorktreeNameBox: true until the user
    // types into it themselves, so it can keep tracking a slugified version of NameBox without
    // ever overwriting something the user actually typed there.
    private bool worktreeNameIsAutoFilled = true;
    private bool suppressWorktreeNameTextChanged;

    // Applies useWorktreeByDefault only the first time a git repo is ever detected in this dialog
    // (typically the initial folder) - once the user has seen and possibly changed the checkbox,
    // browsing to a different repo folder shouldn't silently reset their choice back to the
    // app-wide default.
    private bool worktreeDefaultApplied;

    // Set by UpdateWorktreeSectionAsync whenever FolderBox points at a real git repo, null otherwise -
    // reused by OnAddClick so it doesn't need to re-resolve the same repo root a second time.
    private string? currentRepoRoot;

    private readonly WorktreeSectionModel worktreeModel;

    // The in-flight (or last completed) UpdateWorktreeSectionAsync. Folder changes start it without
    // being able to wait (a constructor and a Browse click handler have nothing to await it with),
    // so OnAddClick awaits it before reading currentRepoRoot/allBranches - otherwise an Add clicked
    // right after a folder change could act on the previous folder's repo state.
    private Task worktreeSectionUpdate = Task.CompletedTask;

    // Bumped by every UpdateWorktreeSectionAsync, so one superseded by a newer folder (a second
    // Browse before the first finished) can tell it is stale after each await and drop its result
    // instead of overwriting the newer folder's branches.
    private int worktreeSectionVersion;

    // True from the moment Add is clicked until its (possibly slow) `git worktree add` finishes.
    // OnClosing refuses to close while set: dismissing the dialog mid-creation would leave a
    // worktree on disk that no session was ever created for.
    private bool isAdding;

    // Backs BranchCombo's ItemsSource (via a CollectionView, so typing can filter without
    // re-querying git) and lets OnAddClick recognize a fully-typed branch name that was never
    // formally "selected" from the dropdown.
    private readonly List<string> allBranches = [];

    // The current BranchCombo filter text, applied by FilterBranch. Kept separate from
    // BranchCombo.Text so it can be reset without fighting the TextChanged handler below.
    private string branchFilterText = string.Empty;

    // True while code is programmatically assigning BranchCombo.SelectedItem/Text (e.g. picking
    // the default branch in RefreshBranches) - suppresses OnBranchComboTextChanged so that
    // assignment doesn't re-filter the list down to just the newly selected item.
    private bool suppressBranchTextChanged;

    // Internal (not public, unlike the class itself) since WorktreeSectionModel is internal - CS0051
    // would otherwise reject a public constructor exposing a less-accessible type. MainWindow is
    // the only caller and lives in this same assembly either way.
    internal AddSessionDialog(string defaultFolder, bool useWorktreeByDefault, bool checkoutSubmodulesByDefault, bool checkoutSubmodulesRecursivelyByDefault, string? worktreeRootFolder, WorktreeSectionModel worktreeModel)
    {
        this.InitializeComponent();
        DarkTitleBar.Apply(this);

        this.worktreeModel = worktreeModel;
        this.useWorktreeByDefault = useWorktreeByDefault;
        this.checkoutSubmodulesByDefault = checkoutSubmodulesByDefault;
        this.checkoutSubmodulesRecursivelyByDefault = checkoutSubmodulesRecursivelyByDefault;
        this.worktreeRootFolder = worktreeRootFolder;
        this.SetFolder(defaultFolder);

        this.Loaded += (_, _) =>
        {
            this.NameBox.Focus();
            this.NameBox.SelectAll();
        };
    }

    // Null until OnAddClick succeeds - see its remarks for why this dialog only ever validates and
    // collects intent now, rather than running git itself.
    public AddSessionIntent? Intent { get; private set; }

    private void SetFolder(string folder)
    {
        this.FolderBox.Text = folder;

        if (this.nameIsAutoFilled)
        {
            this.suppressNameTextChanged = true;
            this.NameBox.Text = FolderDisplayName.GetName(folder);
            this.suppressNameTextChanged = false;
        }

        this.worktreeSectionUpdate = this.UpdateWorktreeSectionAsync(folder);
    }

    /// <summary>
    /// Shows/hides the whole worktree option based on whether Folder is actually inside a git
    /// repo, and (per the explicit git-branches-can-differ-per-folder requirement) refreshes
    /// BranchCombo every time this runs, not just when the checkbox happens to be checked.
    /// </summary>
    private async Task UpdateWorktreeSectionAsync(string folder)
    {
        var version = ++this.worktreeSectionVersion;

        var repoRoot = await this.worktreeModel.TryDetectRepoAsync(folder);
        if (version != this.worktreeSectionVersion)
        {
            return;
        }

        this.currentRepoRoot = repoRoot;
        this.WorktreeSection.Visibility = repoRoot is not null ? Visibility.Visible : Visibility.Collapsed;

        if (repoRoot is not null)
        {
            if (!this.worktreeDefaultApplied)
            {
                this.worktreeDefaultApplied = true;
                this.WorktreeCheckBox.IsChecked = this.useWorktreeByDefault;
                this.CheckoutSubmodulesCheckBox.IsChecked = this.checkoutSubmodulesByDefault;
                this.CheckoutSubmodulesRecursivelyCheckBox.IsChecked = this.checkoutSubmodulesRecursivelyByDefault;
            }

            var branchOptions = await this.worktreeModel.GetBranchOptionsAsync(repoRoot);
            if (version != this.worktreeSectionVersion)
            {
                return;
            }

            this.ApplyBranches(branchOptions);
        }
        else
        {
            this.WorktreeCheckBox.IsChecked = false;
            this.allBranches.Clear();
            this.BranchCombo.ItemsSource = null;
        }

        this.ResizeToContent();
    }

    /// <summary>
    /// WPF's SizeToContent doesn't reliably shrink a NoResize window back down after a child's
    /// Visibility flips to Collapsed post-show (growing works fine; a later shrink can leave the
    /// window at its previous, taller size with the extra space rendered in Window.Background
    /// rather than whatever content used to fill it) - toggling SizeToContent off and back on
    /// forces WPF to redo the measurement instead of trusting its own stale cached size.
    /// </summary>
    private void ResizeToContent()
    {
        this.SizeToContent = SizeToContent.Manual;
        this.SizeToContent = SizeToContent.Height;
    }

    private void ApplyBranches(BranchOptions branchOptions)
    {
        this.allBranches.Clear();
        this.allBranches.AddRange(branchOptions.Branches);

        this.branchFilterText = string.Empty;
        var view = CollectionViewSource.GetDefaultView(this.allBranches);
        view.Filter = this.FilterBranch;
        this.BranchCombo.ItemsSource = view;

        var preselectedBranch = branchOptions.PreselectedBranch;

        this.suppressBranchTextChanged = true;
        this.BranchCombo.SelectedItem = preselectedBranch;
        this.BranchCombo.Text = preselectedBranch ?? string.Empty;

        // Forces BranchCombo's control template (and therefore its internal PART_EditableTextBox)
        // to materialize now, synchronously, while still inside the suppression window above. It
        // otherwise only materializes lazily on this control's first real layout pass - which, the
        // first time this method runs, doesn't happen until WorktreeControls (its Collapsed
        // ancestor) turns Visible via the checkbox. Without this, the internal textbox's Text sync
        // fires TextBoxBase.TextChanged at that later point, after suppressBranchTextChanged has
        // already been reset back to false - so OnBranchComboTextChanged treats the preselected
        // branch name as user-typed filter text and pops the dropdown open, narrowed to just it.
        this.BranchCombo.ApplyTemplate();
        this.suppressBranchTextChanged = false;
    }

    private bool FilterBranch(object item)
    {
        return this.branchFilterText.Length == 0
            || (item is string branch && branch.Contains(this.branchFilterText, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Makes BranchCombo searchable: since IsTextSearchEnabled is off (its built-in search only
    /// jumps to a matching item rather than filtering the list), typing here re-runs FilterBranch
    /// over the full branch list and drops the dropdown open so the narrowed results are visible.
    /// </summary>
    private void OnBranchComboTextChanged(object sender, TextChangedEventArgs e)
    {
        if (this.suppressBranchTextChanged)
        {
            return;
        }

        this.branchFilterText = this.BranchCombo.Text;
        (this.BranchCombo.ItemsSource as ICollectionView)?.Refresh();

        if (this.branchFilterText.Length > 0)
        {
            this.BranchCombo.IsDropDownOpen = true;
        }
    }

    private void OnNameTextChanged(object sender, TextChangedEventArgs e)
    {
        if (this.suppressNameTextChanged)
        {
            return;
        }

        this.nameIsAutoFilled = false;
        this.UpdateWorktreeNameFromSessionName();
    }

    /// <summary>
    /// Keeps WorktreeNameBox tracking a slugified version of the session name (e.g. "Do a
    /// Thing!" -> "do-a-thing") until the user edits WorktreeNameBox directly - mirrors how
    /// SetFolder keeps NameBox tracking the folder name.
    /// </summary>
    private void UpdateWorktreeNameFromSessionName()
    {
        if (!this.worktreeNameIsAutoFilled)
        {
            return;
        }

        this.suppressWorktreeNameTextChanged = true;
        this.WorktreeNameBox.Text = this.NameBox.Text.Slugify();
        this.suppressWorktreeNameTextChanged = false;
    }

    private void OnWorktreeNameTextChanged(object sender, TextChangedEventArgs e)
    {
        if (this.suppressWorktreeNameTextChanged)
        {
            return;
        }

        this.worktreeNameIsAutoFilled = false;
    }

    private void OnBrowseFolderClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Choose a working directory for the new session",
            InitialDirectory = Directory.Exists(this.FolderBox.Text)
                ? this.FolderBox.Text
                : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        this.SetFolder(dialog.FolderName);
    }

    private void OnWorktreeCheckedChanged(object sender, RoutedEventArgs e)
    {
        var isChecked = this.WorktreeCheckBox.IsChecked == true;
        this.WorktreeControls.Visibility = isChecked ? Visibility.Visible : Visibility.Collapsed;
        this.ResizeToContent();

        // Jumps straight to the field the user almost always wants to touch next - with its
        // auto-filled slug preselected so typing replaces it outright instead of requiring a
        // manual select-all first.
        if (isChecked)
        {
            this.WorktreeNameBox.Focus();
            this.WorktreeNameBox.SelectAll();
        }
    }

    private void OnCheckoutSubmodulesCheckedChanged(object sender, RoutedEventArgs e)
    {
        this.CheckoutSubmodulesRecursivelyPanel.Visibility = this.CheckoutSubmodulesCheckBox.IsChecked == true
            ? Visibility.Visible
            : Visibility.Collapsed;
        this.ResizeToContent();
    }

    /// <summary>
    /// Validates the form and closes with the collected <see cref="Intent"/> - this dialog no
    /// longer runs `git worktree add`/`git submodule update` itself for the submodule-checkout case
    /// (both can now be slow, and blocking the whole modal dialog on them was the reason this
    /// feature exists). The caller (MainWindow.OnAddSession) creates the session immediately with
    /// the worktree's deterministic, not-yet-existing path and hands the actual git work to
    /// SessionProvisioningService. A plain worktree creation (no submodules) is normally fast, so it
    /// still runs here - now awaited, with Add disabled and closing blocked until it finishes.
    /// </summary>
    private async void OnAddClick(object sender, RoutedEventArgs e)
    {
        var addButton = (Button)sender;
        addButton.IsEnabled = false;
        this.isAdding = true;

        AddSessionIntent? intent;
        try
        {
            intent = await this.BuildIntentAsync();
        }
        finally
        {
            // Reset before DialogResult is assigned below: OnClosing refuses to close while isAdding.
            this.isAdding = false;
            addButton.IsEnabled = true;
        }

        if (intent is not null)
        {
            this.Intent = intent;
            this.DialogResult = true;
        }
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (this.isAdding)
        {
            e.Cancel = true;
        }

        base.OnClosing(e);
    }

    /// <summary>Null when validation failed (the error is already shown) or creating the worktree failed.</summary>
    private async Task<AddSessionIntent?> BuildIntentAsync()
    {
        // Folder changes kick off the repo/branch lookup without waiting for it, so settle it first -
        // currentRepoRoot and allBranches below must describe the folder that is actually chosen now.
        await this.worktreeSectionUpdate;

        var name = this.NameBox.Text.Trim();
        if (name.Length == 0)
        {
            this.ShowError("Session name cannot be empty.");
            return null;
        }

        var folder = this.FolderBox.Text.Trim();
        if (folder.Length == 0 || !Directory.Exists(folder))
        {
            this.ShowError("Choose a valid folder.");
            return null;
        }

        if (this.WorktreeCheckBox.IsChecked != true)
        {
            return new AddSessionIntent(name, folder, RepoRoot: null, WorktreeName: null, BaseBranch: null, CheckoutSubmodules: false, CheckoutSubmodulesRecursively: false);
        }

        var worktreeName = this.WorktreeNameBox.Text.Trim();
        if (worktreeName.Length == 0)
        {
            this.ShowError("Worktree name cannot be empty.");
            return null;
        }

        // BranchCombo is editable so a user can search-and-type instead of picking with the
        // mouse; SelectedItem is only null-safe if git commits (via Enter/arrow keys), so a
        // fully-typed exact match is accepted too rather than forcing an explicit pick.
        var baseBranch = this.BranchCombo.SelectedItem as string ?? this.BranchCombo.Text.Trim();
        if (!this.allBranches.Contains(baseBranch))
        {
            this.ShowError("Choose a branch to create the worktree from.");
            return null;
        }

        if (this.currentRepoRoot is not { } repoRoot)
        {
            this.ShowError("The selected folder is not inside a git repository.");
            return null;
        }

        var checkoutSubmodules = this.CheckoutSubmodulesCheckBox.IsChecked == true;
        var checkoutRecursively = this.CheckoutSubmodulesRecursivelyCheckBox.IsChecked == true;

        if (!checkoutSubmodules)
        {
            // Only the submodule-checkout path is backgrounded (see AddSessionIntent's remarks) -
            // a plain worktree creation is normally fast enough that creating it here is still the
            // simpler choice.
            var created = await this.worktreeModel.CreateWorktreeAsync(repoRoot, worktreeName, baseBranch, this.worktreeRootFolder);
            if (!created.Success)
            {
                this.ShowError(created.Error);
                return null;
            }

            return new AddSessionIntent(name, created.WorktreePath, RepoRoot: null, WorktreeName: null, BaseBranch: null, CheckoutSubmodules: false, CheckoutSubmodulesRecursively: false);
        }

        var repositoryName = await this.worktreeModel.GetRepositoryNameAsync(repoRoot);
        var deterministicWorktreePath = this.worktreeModel.ComputeWorktreePath(repoRoot, worktreeName, repositoryName, this.worktreeRootFolder);
        return new AddSessionIntent(name, deterministicWorktreePath, repoRoot, worktreeName, baseBranch, CheckoutSubmodules: true, checkoutRecursively);
    }

    private void ShowError(string message)
    {
        this.ErrorText.Text = message;
        this.ErrorText.Visibility = Visibility.Visible;
    }
}
