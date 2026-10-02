using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ClosedXML.Excel;
using Microsoft.Win32;
using MultiClod.App.Native;
using MultiClod.Git.Operations;

namespace MultiClod.App.BatchStart;

public partial class BatchStartWindow : Window
{
    private readonly ObservableCollection<BatchStartRowViewModel> rows = new();
    private readonly BatchStartPlanningModel planningModel;
    private string defaultDirectory = string.Empty;

    // Revalidation is asynchronous now (git runs off the UI thread), so two edits - or an edit
    // during a full revalidation - can overlap. Every revalidation goes through this gate so they
    // run strictly one at a time, in the order they were requested (the planning model's caches
    // are not safe for concurrent use either), and pendingRevalidations keeps Start Sessions
    // disabled until the grid reflects the latest edits.
    private readonly SemaphoreSlim revalidationGate = new(1, 1);
    private int pendingRevalidations;

    public BatchStartWindow(
        bool useWorktreesByDefault,
        bool checkoutSubmodulesByDefault,
        bool checkoutSubmodulesRecursivelyByDefault,
        IRepositoryInspector repository,
        IWorktreeManager worktrees,
        string? preloadWorkbookPath = null)
    {
        this.InitializeComponent();
        DarkTitleBar.Apply(this);

        this.planningModel = new BatchStartPlanningModel(repository, worktrees);

        this.RowsGrid.ItemsSource = this.rows;

        this.UseWorktreesCheckBox.IsChecked = useWorktreesByDefault;
        this.CheckoutSubmodulesCheckBox.IsChecked = checkoutSubmodulesByDefault;
        this.CheckoutSubmodulesRecursivelyCheckBox.IsChecked = checkoutSubmodulesRecursivelyByDefault;
        this.WorktreeSubmoduleControls.Visibility = useWorktreesByDefault ? Visibility.Visible : Visibility.Collapsed;
        this.CheckoutSubmodulesRecursivelyPanel.Visibility = checkoutSubmodulesByDefault ? Visibility.Visible : Visibility.Collapsed;

        // Loaded (not the ctor) so the load - and any header error it reports - goes through
        // exactly the same path, and has a shown window to report into, as the Browse button.
        if (preloadWorkbookPath is not null)
        {
            this.Loaded += async (_, _) => await this.LoadWorkbookAsync(preloadWorkbookPath);
        }
    }

    /// <summary>Set by OnStartSessionsClick right before closing with DialogResult=true.</summary>
    internal IReadOnlyList<BatchStartSessionPlan>? Plans { get; private set; }

    internal bool CheckoutSubmodules => this.CheckoutSubmodulesCheckBox.IsChecked == true;

    internal bool CheckoutSubmodulesRecursively => this.CheckoutSubmodulesRecursivelyCheckBox.IsChecked == true;

    private bool UseWorktrees => this.UseWorktreesCheckBox.IsChecked == true;

    private void OnSaveTemplateClick(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Save Batch Start template",
            FileName = "batch-start-template.xlsx",
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            DefaultExt = ".xlsx",
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            BatchStartTemplateWriter.Write(dialog.FileName);
        }
        catch (IOException ex)
        {
            this.ShowError($"Could not save the template: {ex.Message}");
        }
    }

    private async void OnBrowseClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Choose a Batch Start workbook",
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        await this.LoadWorkbookAsync(dialog.FileName);
    }

    private async void OnSetDefaultDirectoryClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Choose the default working directory",
            InitialDirectory = Directory.Exists(this.defaultDirectory) ? this.defaultDirectory : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        this.defaultDirectory = dialog.FolderName;
        this.DefaultDirectoryText.Text = $"Default directory (used for rows with a blank Directory): {this.defaultDirectory}";

        await this.RevalidateAllRowsAsync();
    }

    private async void OnUseWorktreesCheckedChanged(object sender, RoutedEventArgs e)
    {
        this.WorktreeSubmoduleControls.Visibility = this.UseWorktrees ? Visibility.Visible : Visibility.Collapsed;
        await this.RevalidateAllRowsAsync();
    }

    private void OnCheckoutSubmodulesCheckedChanged(object sender, RoutedEventArgs e)
    {
        this.CheckoutSubmodulesRecursivelyPanel.Visibility = this.CheckoutSubmodulesCheckBox.IsChecked == true
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void OnCreateDirectoriesCheckedChanged(object sender, RoutedEventArgs e)
    {
        this.RefreshStartButtonState();
    }

    private void OnStartSessionsClick(object sender, RoutedEventArgs e)
    {
        // The button is disabled while revalidating, but IsDefault/keyboard paths shouldn't be able
        // to start sessions from a grid that hasn't caught up with the latest edits.
        if (this.pendingRevalidations > 0)
        {
            return;
        }

        var errors = this.GetBlockingErrors();
        if (errors.Count > 0)
        {
            this.ValidationText.Text = string.Join("\n", errors);
            this.ValidationText.Visibility = Visibility.Visible;
            return;
        }

        if (this.CreateDirectoriesCheckBox.Visibility == Visibility.Visible && this.CreateDirectoriesCheckBox.IsChecked == true)
        {
            foreach (var row in this.rows.Where(row => row.HasResolvedDirectory && !row.DirectoryExists && !row.WillCreateWorktree))
            {
                try
                {
                    Directory.CreateDirectory(row.ResolvedDirectory);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    this.ValidationText.Text = $"Could not create \"{row.ResolvedDirectory}\": {ex.Message}";
                    this.ValidationText.Visibility = Visibility.Visible;
                    return;
                }
            }
        }

        if (this.rows.Count > 3)
        {
            var confirmed = MessageBox.Show(
                this,
                $"Start {this.rows.Count} Claude sessions now?",
                "Batch Start",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes;
            if (!confirmed)
            {
                return;
            }
        }

        this.Plans = this.rows.Select(row => new BatchStartSessionPlan(
            row.SessionName,
            row.Prompt.Length > 0 ? row.Prompt : null,
            row.WillCreateWorktree ? null : row.ResolvedDirectory,
            row.WillCreateWorktree ? row.RepoRoot : null,
            row.EffectiveFromBranch,
            row.EffectiveToBranch,
            row.ToBranchExistsLocally)).ToList();

        this.DialogResult = true;
    }

    private async Task LoadWorkbookAsync(string filePath)
    {
        try
        {
            using var workbook = new XLWorkbook(filePath);
            var sheet = workbook.Worksheets.First();

            var (headerError, parsedRows) = BatchStartRowParser.Parse(sheet);
            if (headerError is not null)
            {
                this.ShowError(headerError);
                return;
            }

            this.HideError();

            foreach (var existingRow in this.rows)
            {
                existingRow.PropertyChanged -= this.OnRowPropertyChanged;
            }

            this.rows.Clear();
            foreach (var parsedRow in parsedRows)
            {
                var row = new BatchStartRowViewModel(parsedRow);
                row.PropertyChanged += this.OnRowPropertyChanged;
                this.rows.Add(row);
            }

            this.LoadedFileText.Text = $"{Path.GetFileName(filePath)} - {parsedRows.Count} session(s)";

            await this.RevalidateAllRowsAsync();
        }
        catch (Exception ex)
        {
            // Covers both IO failures and ClosedXML's own parse exceptions for a malformed/
            // non-Excel file - this is an external-file boundary, so any failure here should
            // surface as a friendly error rather than crash the window.
            this.ShowError($"Could not read \"{Path.GetFileName(filePath)}\": {ex.Message}");
        }
    }

    private async void OnRowPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not BatchStartRowViewModel row)
        {
            return;
        }

        if (e.PropertyName is nameof(BatchStartRowViewModel.Directory) or nameof(BatchStartRowViewModel.FromBranch) or nameof(BatchStartRowViewModel.ToBranch))
        {
            // The default directory and worktree toggle are read when the revalidation actually
            // runs (inside the lambda), not when it was requested, so a queued one never uses
            // values the user has since changed.
            await this.RunRevalidationAsync(() => this.planningModel.RevalidateRowAsync(row, this.defaultDirectory, this.UseWorktrees));
        }

        this.RefreshStartButtonState();
    }

    private Task RevalidateAllRowsAsync() =>
        this.RunRevalidationAsync(() => this.planningModel.RevalidateAllAsync(this.rows, this.defaultDirectory, this.UseWorktrees));

    private async Task RunRevalidationAsync(Func<Task> revalidate)
    {
        this.pendingRevalidations++;
        this.RefreshStartButtonState();

        try
        {
            await this.revalidationGate.WaitAsync();
            try
            {
                await revalidate();
            }
            finally
            {
                this.revalidationGate.Release();
            }
        }
        finally
        {
            this.pendingRevalidations--;
        }

        this.RefreshMissingDirectoriesUi();
    }

    private void RefreshMissingDirectoriesUi()
    {
        var missingCount = this.planningModel.CountMissingDirectories(this.rows);
        if (missingCount == 0)
        {
            this.CreateDirectoriesCheckBox.Visibility = Visibility.Collapsed;
            this.CreateDirectoriesCheckBox.IsChecked = false;
        }
        else
        {
            this.CreateDirectoriesCheckBox.Visibility = Visibility.Visible;
            this.CreateDirectoriesCheckBox.Content = $"Create {missingCount} missing director{(missingCount == 1 ? "y" : "ies")}";
        }

        this.RefreshStartButtonState();
    }

    private void RefreshStartButtonState()
    {
        var canStart = this.rows.Count > 0 && this.pendingRevalidations == 0 && this.GetBlockingErrors().Count == 0;
        this.StartSessionsButton.IsEnabled = canStart;
        if (canStart)
        {
            this.ValidationText.Visibility = Visibility.Collapsed;
        }
    }

    /// <summary>
    /// Everything that must be fixed before Start Sessions can run - checked both live (to drive
    /// the button's enabled state) and again at click time (to show the actual messages, since the
    /// button being enabled already means this is empty, but recomputing is cheap and avoids ever
    /// trusting stale state).
    /// </summary>
    private List<string> GetBlockingErrors()
    {
        var errors = new List<string>();

        var unresolvedRows = this.rows.Where(row => !row.HasResolvedDirectory).ToList();
        if (unresolvedRows.Count > 0)
        {
            var names = string.Join(", ", unresolvedRows.Select(row => row.SessionName));
            errors.Add($"Set a default directory above, or give these rows their own Directory: {names}.");
        }

        if (this.planningModel.CountMissingDirectories(this.rows) > 0 && this.CreateDirectoriesCheckBox.IsChecked != true)
        {
            errors.Add("Check the \"Create missing directories\" box above, or create the missing directories manually.");
        }

        errors.AddRange(this.planningModel.GetInvalidFromBranchErrors(this.rows));
        errors.AddRange(this.rows.Select(row => row.PromptError).OfType<string>());

        return errors;
    }

    private void ShowError(string message)
    {
        this.ErrorText.Text = message;
        this.ErrorText.Visibility = Visibility.Visible;
    }

    private void HideError()
    {
        this.ErrorText.Visibility = Visibility.Collapsed;
    }
}
