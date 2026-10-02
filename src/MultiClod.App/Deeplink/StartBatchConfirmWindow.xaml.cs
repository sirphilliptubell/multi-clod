using System.Windows;
using System.Windows.Controls;
using MultiClod.App.Native;

namespace MultiClod.App.Deeplink;

/// <summary>
/// The single prompt a sessions/start/batch link shows before anything is fetched: the exact
/// source, a warning line for non-https sources, and the project to start the batch in (an
/// existing one, or a new name that is only created once Start Sessions succeeds). See the
/// "Confirm dialog and project choice" requirement in the url-protocols spec.
/// </summary>
public partial class StartBatchConfirmWindow : Window
{
    private const string NewProjectEntry = "New project...";

    private readonly Func<string, string?> validateNewName;

    internal StartBatchConfirmWindow(
        StartBatchLink link,
        IReadOnlyList<string> projectEntries,
        ProjectPickerState initial,
        Func<string, string?> validateNewName)
    {
        this.InitializeComponent();
        DarkTitleBar.Apply(this);

        this.validateNewName = validateNewName;
        this.SourceBox.Text = link.Source;

        var warning = UrlSourceKinds.DescribeWarning(link.SourceKind);
        if (warning is not null)
        {
            this.WarningText.Text = warning;
            this.WarningText.Visibility = Visibility.Visible;
        }

        foreach (var entry in projectEntries)
        {
            this.ProjectCombo.Items.Add(entry);
        }

        this.ProjectCombo.Items.Add(NewProjectEntry);

        this.NewProjectBox.Text = initial.NewProjectName;
        this.ProjectCombo.SelectedItem = initial.IsNewProject ? NewProjectEntry : initial.SelectedExisting;
        this.Loaded += (_, _) => this.OkButton.Focus();
    }

    /// <summary>Set when the dialog closes with DialogResult=true.</summary>
    internal StartBatchProjectChoice? Choice { get; private set; }

    private bool IsNewProjectSelected => Equals(this.ProjectCombo.SelectedItem, NewProjectEntry);

    private void OnProjectSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        this.NewProjectBox.Visibility = this.IsNewProjectSelected ? Visibility.Visible : Visibility.Collapsed;
        if (this.IsNewProjectSelected)
        {
            this.NewProjectBox.Focus();
            this.NewProjectBox.SelectAll();
        }

        this.Revalidate();
    }

    private void OnNewProjectTextChanged(object sender, TextChangedEventArgs e)
    {
        this.Revalidate();
    }

    // OK is disabled (with the reason shown) rather than validated on click, so a bad new-project
    // name can never reach the download step.
    private void Revalidate()
    {
        // SelectionChanged can fire from InitializeComponent/ctor before the controls exist.
        if (this.OkButton is null || this.ErrorText is null)
        {
            return;
        }

        string? error = null;
        if (this.ProjectCombo.SelectedItem is null)
        {
            error = "Choose a project.";
        }
        else if (this.IsNewProjectSelected)
        {
            error = this.validateNewName(this.NewProjectBox.Text.Trim());
        }

        this.ErrorText.Text = error ?? string.Empty;
        this.ErrorText.Visibility = error is null ? Visibility.Collapsed : Visibility.Visible;
        this.OkButton.IsEnabled = error is null;
    }

    private void OnOkClick(object sender, RoutedEventArgs e)
    {
        this.Choice = this.IsNewProjectSelected
            ? StartBatchProjectChoice.New(this.NewProjectBox.Text.Trim())
            : StartBatchProjectChoice.Existing((string)this.ProjectCombo.SelectedItem);
        this.DialogResult = true;
    }
}
