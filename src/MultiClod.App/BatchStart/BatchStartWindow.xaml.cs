using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using ClosedXML.Excel;
using Microsoft.Win32;
using MultiClod.App.Git;
using MultiClod.App.Native;

namespace MultiClod.App.BatchStart;

public partial class BatchStartWindow : Window
{
    private readonly ObservableCollection<BatchStartRowViewModel> rows = new();
    private readonly BatchStartPlanningModel planningModel = new(new GitRepositoryAdapter());
    private string defaultDirectory = string.Empty;

    public BatchStartWindow()
    {
        this.InitializeComponent();
        DarkTitleBar.Apply(this);

        this.RowsGrid.ItemsSource = this.rows;
    }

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

    private void OnBrowseClick(object sender, RoutedEventArgs e)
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

        this.LoadWorkbook(dialog.FileName);
    }

    private void OnSetDefaultDirectoryClick(object sender, RoutedEventArgs e)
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

        this.planningModel.RevalidateAll(this.rows, this.defaultDirectory);
        this.RefreshMissingDirectoriesUi();
    }

    private void LoadWorkbook(string filePath)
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

            this.planningModel.RevalidateAll(this.rows, this.defaultDirectory);
            this.RefreshMissingDirectoriesUi();
        }
        catch (Exception ex)
        {
            // Covers both IO failures and ClosedXML's own parse exceptions for a malformed/
            // non-Excel file - this is an external-file boundary, so any failure here should
            // surface as a friendly error rather than crash the window.
            this.ShowError($"Could not read \"{Path.GetFileName(filePath)}\": {ex.Message}");
        }
    }

    private void OnRowPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(BatchStartRowViewModel.Directory) || sender is not BatchStartRowViewModel row)
        {
            return;
        }

        this.planningModel.RevalidateRow(row, this.defaultDirectory);
        this.RefreshMissingDirectoriesUi();
    }

    private void RefreshMissingDirectoriesUi()
    {
        var missingCount = this.planningModel.CountMissingDirectories(this.rows);
        if (missingCount == 0)
        {
            this.CreateDirectoriesCheckBox.Visibility = Visibility.Collapsed;
            this.CreateDirectoriesCheckBox.IsChecked = false;
            return;
        }

        this.CreateDirectoriesCheckBox.Visibility = Visibility.Visible;
        this.CreateDirectoriesCheckBox.Content = $"Create {missingCount} missing director{(missingCount == 1 ? "y" : "ies")}";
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
