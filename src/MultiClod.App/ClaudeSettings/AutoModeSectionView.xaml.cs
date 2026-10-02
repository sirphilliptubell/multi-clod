using System.Windows;
using System.Windows.Controls;

namespace MultiClod.App.ClaudeSettings;

/// <summary>
/// The "Auto mode classifier" section of the Claude Settings page: explains the classifier and hosts
/// one <see cref="AutoModeListEditor"/> per list plus the classify-all-shell toggle. Every user action
/// goes through <see cref="AutoModeSettingsModel"/> and the resulting state is pushed back into the
/// controls, so what's shown is always what the file contains.
/// </summary>
internal sealed partial class AutoModeSectionView : UserControl
{
    private AutoModeSettingsModel? model;
    private bool isApplying;

    public AutoModeSectionView()
    {
        this.InitializeComponent();

        foreach (var editor in new[] { this.EnvironmentEditor, this.AllowEditor, this.SoftDenyEditor, this.HardDenyEditor })
        {
            var kind = editor.Kind;
            editor.EntryAdded += (_, text) => this.Apply(this.model!.AddEntry(kind, text));
            editor.EntryEdited += (_, edit) => this.Apply(this.model!.EditEntry(kind, edit.Index, edit.OldText, edit.NewText));
            editor.EntryRemoved += (_, text) => this.Apply(this.model!.RemoveEntry(kind, text));
            editor.DefaultsToggled += (_, include) => this.Apply(this.model!.SetIncludeDefaults(kind, include));
        }
    }

    /// <summary>Raised after every load and edit with the state now on disk, for the page's error banner.</summary>
    public event EventHandler<AutoModeState>? StateChanged;

    public void Initialize(AutoModeSettingsModel model)
    {
        this.model = model;
    }

    public void Reload()
    {
        this.Apply(this.model!.Load());
    }

    private void Apply(AutoModeState state)
    {
        foreach (var editor in new[] { this.EnvironmentEditor, this.AllowEditor, this.SoftDenyEditor, this.HardDenyEditor })
        {
            editor.Show(state.Settings?.Get(editor.Kind) ?? new AutoModeList(editor.Kind, false, []));
        }

        // Setting IsChecked from the file must not be mistaken for the user flipping the toggle.
        this.isApplying = true;
        try
        {
            this.ClassifyAllShellToggle.IsChecked = state.Settings?.ClassifyAllShell ?? false;
        }
        finally
        {
            this.isApplying = false;
        }

        // Nothing is editable while the file can't be shown: the controls would act on a document we refused to read.
        this.IsEnabled = state.IsEditable;
        this.StateChanged?.Invoke(this, state);
    }

    // Checked/Unchecked rather than Click, so toggling through UI Automation (screen readers) writes the file too.
    private void OnClassifyAllShellChanged(object sender, RoutedEventArgs e)
    {
        if (!this.isApplying)
        {
            this.Apply(this.model!.SetClassifyAllShell(this.ClassifyAllShellToggle.IsChecked == true));
        }
    }
}
