using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using ClosedXML.Excel;
using Microsoft.Win32;
using MultiClod.App.Native;

namespace MultiClod.App.BatchStart;

public partial class BatchStartWindow : Window
{
    private readonly ObservableCollection<BatchStartParsedRow> rows = new();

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
            this.rows.Clear();
            foreach (var row in parsedRows)
            {
                this.rows.Add(row);
            }

            this.LoadedFileText.Text = $"{Path.GetFileName(filePath)} - {parsedRows.Count} session(s)";
        }
        catch (Exception ex)
        {
            // Covers both IO failures and ClosedXML's own parse exceptions for a malformed/
            // non-Excel file - this is an external-file boundary, so any failure here should
            // surface as a friendly error rather than crash the window.
            this.ShowError($"Could not read \"{Path.GetFileName(filePath)}\": {ex.Message}");
        }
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
