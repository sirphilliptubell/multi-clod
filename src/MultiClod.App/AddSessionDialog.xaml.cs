using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;
using Microsoft.Win32;
using MultiClod.App.Extensions;
using MultiClod.App.Git;
using MultiClod.App.Native;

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

    // Set by UpdateWorktreeSection whenever FolderBox points at a real git repo, null otherwise -
    // reused by OnAddClick so it doesn't need to re-resolve the same repo root a second time.
    private string? currentRepoRoot;

    private readonly WorktreeSectionModel worktreeModel;

    // Debounces the git-repo detection/branch refresh that follows a folder change, so typing or
    // pasting a path doesn't shell out to git on every keystroke.
    private readonly DispatcherTimer worktreeUpdateTimer = new() { Interval = TimeSpan.FromMilliseconds(300) };

    // The validated, normalized folder (set by UpdateFolderValidation) - null while the path is
    // empty/invalid, which is also what keeps AddButton disabled.
    private string? validatedFolder;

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

    public AddSessionDialog(string defaultFolder, bool useWorktreeByDefault, string? worktreesRootFolder = null)
    {
        this.InitializeComponent();
        DarkTitleBar.Apply(this);

        this.worktreeModel = new WorktreeSectionModel(new GitRepositoryAdapter(), new GitWorktreeAdapter(worktreesRootFolder));

        this.useWorktreeByDefault = useWorktreeByDefault;
        this.worktreeUpdateTimer.Tick += (_, _) =>
        {
            this.worktreeUpdateTimer.Stop();
            this.UpdateWorktreeSection(this.validatedFolder);
        };
        this.SetFolder(defaultFolder);

        this.Loaded += (_, _) =>
        {
            this.NameBox.Focus();
            this.NameBox.SelectAll();
        };
    }

    public string SessionName { get; private set; } = string.Empty;

    public string WorkingDirectory { get; private set; } = string.Empty;

    // Programmatic folder change (initial default, Browse...): OnFolderTextChanged does the
    // validation and name auto-fill, then the worktree refresh is applied right away instead of
    // waiting out the typing debounce.
    private void SetFolder(string folder)
    {
        this.FolderBox.Text = folder;
        this.worktreeUpdateTimer.Stop();
        this.UpdateWorktreeSection(this.validatedFolder);
    }

    private void OnFolderTextChanged(object sender, TextChangedEventArgs e)
    {
        this.UpdateFolderValidation();

        if (this.nameIsAutoFilled && this.validatedFolder is { } folder)
        {
            this.suppressNameTextChanged = true;
            this.NameBox.Text = FolderDisplayName.GetName(folder);
            this.suppressNameTextChanged = false;
        }

        this.worktreeUpdateTimer.Stop();
        this.worktreeUpdateTimer.Start();
    }

    /// <summary>
    /// Pasted paths often arrive quoted (Explorer's "Copy as path") or with stray whitespace, so
    /// both are stripped. A path is acceptable if it already is a directory, or if it could be
    /// created: fully qualified, on a drive/share that exists, with no file in the way of any
    /// missing segment. Add stays disabled otherwise.
    /// </summary>
    private void UpdateFolderValidation()
    {
        this.validatedFolder = null;
        var hint = string.Empty;
        var isError = false;

        var raw = this.FolderBox.Text.Trim().Trim('"').Trim();
        if (raw.Length == 0)
        {
            hint = "Enter a folder path.";
            isError = true;
        }
        else if (!TryNormalizeFolder(raw, out var full, out var willCreate, out var problem))
        {
            hint = problem;
            isError = true;
        }
        else
        {
            this.validatedFolder = full;
            if (willCreate)
            {
                hint = "This folder doesn't exist yet - it will be created when you click Add.";
            }
        }

        this.AddButton.IsEnabled = this.validatedFolder is not null;
        this.FolderHintText.Text = hint;
        this.FolderHintText.Foreground = (System.Windows.Media.Brush)this.FindResource(isError ? "Theme.Brush.Error" : "Theme.Brush.SecondaryForeground");
        this.FolderHintText.Visibility = hint.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        this.ResizeToContent();
    }

    private static bool TryNormalizeFolder(string path, out string full, out bool willCreate, out string problem)
    {
        full = string.Empty;
        willCreate = false;
        problem = string.Empty;

        try
        {
            if (!Path.IsPathFullyQualified(path))
            {
                problem = "Enter a full path, e.g. C:\\Projects\\my-app.";
                return false;
            }

            full = Path.GetFullPath(path);
            var root = Path.GetPathRoot(full);
            if (root is null || !Directory.Exists(root))
            {
                problem = "That drive or share isn't available.";
                return false;
            }

            if (File.Exists(full))
            {
                problem = "That path is a file, not a folder.";
                return false;
            }

            if (Directory.Exists(full))
            {
                return true;
            }

            // Nearest existing ancestor must be a real directory (not a file) for CreateDirectory to succeed.
            for (var ancestor = Path.GetDirectoryName(full); ancestor is not null; ancestor = Path.GetDirectoryName(ancestor))
            {
                if (File.Exists(ancestor))
                {
                    problem = $"\"{Path.GetFileName(ancestor)}\" is a file, so a folder can't be created inside it.";
                    return false;
                }

                if (Directory.Exists(ancestor))
                {
                    break;
                }
            }

            willCreate = true;
            return true;
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException or IOException or UnauthorizedAccessException)
        {
            problem = "That isn't a valid folder path.";
            return false;
        }
    }

    /// <summary>
    /// Shows/hides the whole worktree option based on whether Folder is actually inside a git
    /// repo, and (per the explicit git-branches-can-differ-per-folder requirement) refreshes
    /// BranchCombo every time this runs, not just when the checkbox happens to be checked.
    /// </summary>
    private void UpdateWorktreeSection(string? folder)
    {
        var repoRoot = string.Empty;
        var isGitRepo = folder is not null && Directory.Exists(folder) && this.worktreeModel.TryDetectRepo(folder, out repoRoot);
        this.currentRepoRoot = isGitRepo ? repoRoot : null;
        this.WorktreeSection.Visibility = isGitRepo ? Visibility.Visible : Visibility.Collapsed;

        if (isGitRepo)
        {
            if (!this.worktreeDefaultApplied)
            {
                this.worktreeDefaultApplied = true;
                this.WorktreeCheckBox.IsChecked = this.useWorktreeByDefault;
            }

            this.RefreshBranches(repoRoot);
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

    private void RefreshBranches(string repoRoot)
    {
        var branchOptions = this.worktreeModel.GetBranchOptions(repoRoot);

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
            InitialDirectory = this.validatedFolder is { } current && Directory.Exists(current)
                ? current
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

    private void OnAddClick(object sender, RoutedEventArgs e)
    {
        if (this.worktreeUpdateTimer.IsEnabled)
        {
            this.worktreeUpdateTimer.Stop();
            this.UpdateWorktreeSection(this.validatedFolder);
        }

        var name = this.NameBox.Text.Trim();
        if (name.Length == 0)
        {
            this.ShowError("Session name cannot be empty.");
            return;
        }

        if (this.validatedFolder is not { } folder)
        {
            this.ShowError("Choose a valid folder.");
            return;
        }

        try
        {
            Directory.CreateDirectory(folder);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            this.ShowError($"Couldn't create the folder: {ex.Message}");
            return;
        }

        var workingDirectory = folder;

        if (this.WorktreeCheckBox.IsChecked == true)
        {
            var worktreeName = this.WorktreeNameBox.Text.Trim();
            if (worktreeName.Length == 0)
            {
                this.ShowError("Worktree name cannot be empty.");
                return;
            }

            // BranchCombo is editable so a user can search-and-type instead of picking with the
            // mouse; SelectedItem is only null-safe if git commits (via Enter/arrow keys), so a
            // fully-typed exact match is accepted too rather than forcing an explicit pick.
            var baseBranch = this.BranchCombo.SelectedItem as string ?? this.BranchCombo.Text.Trim();
            if (!this.allBranches.Contains(baseBranch))
            {
                this.ShowError("Choose a branch to create the worktree from.");
                return;
            }

            if (this.currentRepoRoot is not { } repoRoot)
            {
                this.ShowError("The selected folder is not inside a git repository.");
                return;
            }

            if (!this.worktreeModel.TryCreateWorktree(repoRoot, worktreeName, baseBranch, out workingDirectory, out var error))
            {
                this.ShowError(error);
                return;
            }
        }

        this.SessionName = name;
        this.WorkingDirectory = workingDirectory;
        this.DialogResult = true;
    }

    private void ShowError(string message)
    {
        this.ErrorText.Text = message;
        this.ErrorText.Visibility = Visibility.Visible;
    }
}
