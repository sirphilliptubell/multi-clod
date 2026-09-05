using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MultiClod.App.MarkdownEditor;

namespace MultiClod.App.Frontmatter;

/// <summary>
/// Structured-fields-on-the-left, raw-YAML-plus-body-on-the-right editor behavior shared by
/// Skills.SkillEditor.SkillEditorView and OutputStyles.OutputStyleEditor.OutputStyleEditorView -
/// everything about the dirty-tracking state machine, the frontmatter-YAML-textarea &lt;-&gt;
/// left-panel acyclic sync, leaf-name (folder/file name) sanitize+validate+error handling, field
/// dimming, and save/Ctrl+S wiring is identical between the two; only the curated field list
/// itself, and a handful of user-facing nouns, differ per document kind.
///
/// The left panel's curated fields and the top-right frontmatter YAML textarea are kept in sync
/// live, on every keystroke rather than waiting for a field to lose focus: a left-panel edit
/// regenerates the textarea immediately (unless it currently has keyboard focus, so in-progress
/// typing there is never clobbered), and the textarea pushes back into the left panel as soon as
/// its text parses as a YAML mapping - while it doesn't parse, the left panel just keeps its
/// last-known-good values, an inline error shows, and Save is blocked (see
/// SyncFrontmatterFromLeftPanel/OnFrontmatterYamlTextChanged). This stays acyclic because only one
/// side is ever mid-edit at a time (WPF focus is exclusive) and every programmatic write to the
/// other side is wrapped in a suppress flag that blocks its own change handlers from re-firing.
///
/// A concrete subclass's own XAML wires its named elements' events directly to this base class's
/// methods (e.g. `TextChanged="OnFrontmatterYamlTextChanged"`) - WPF resolves handler names against
/// inherited members, so nothing here needs the subclass to forward calls explicitly. What each
/// subclass supplies instead: the control-accessor and behavior-hook members below, plus whatever
/// is genuinely unique to its own curated field set.
/// </summary>
internal abstract class FrontmatterEditorViewBase<TFrontmatter> : UserControl
    where TFrontmatter : FrontmatterMapping
{
    private readonly FrontmatterDocumentShape<TFrontmatter> shape;
    private readonly LeafNameValidator leafNameValidator;

    private FrontmatterDocument<TFrontmatter>? document;
    private bool isStructuralMode;
    private bool suppressFieldEvents;
    private bool suppressYamlBoxSync;
    private bool leftPanelDirty;
    private bool yamlBoxDirty;
    private bool frontmatterYamlValid = true;

    protected FrontmatterEditorViewBase(FrontmatterDocumentShape<TFrontmatter> shape, LeafNameValidator leafNameValidator)
    {
        this.shape = shape;
        this.leafNameValidator = leafNameValidator;
    }

    public bool IsDirty => this.leftPanelDirty || this.yamlBoxDirty || this.BodyRenderEditControl.IsDirty;

    internal event EventHandler<string>? DocumentSaved;

    // --- Control accessors - each subclass returns its own generated x:Name field -----------------

    protected abstract TextBox LeafNameBox { get; }

    protected abstract TextBlock LeafNameErrorText { get; }

    protected abstract TextBox FrontmatterYamlTextBox { get; }

    protected abstract TextBlock FrontmatterYamlErrorTextBlock { get; }

    protected abstract Panel StructuredFieldsHostPanel { get; }

    protected abstract UIElement StructuralFallbackNoticeElement { get; }

    protected abstract Button SaveButtonControl { get; }

    protected abstract MarkdownRenderEditControl BodyRenderEditControl { get; }

    // --- Behavior hooks - genuinely type-specific ---------------------------------------------

    /// <summary>User-facing noun for messages, e.g. "skill" / "output style".</summary>
    protected abstract string DocumentNoun { get; }

    /// <summary>Passed to <see cref="MarkdownRenderEditControl.DocumentDisplayName"/>, e.g. "this skill's body".</summary>
    protected abstract string BodyDisplayName { get; }

    /// <summary>Populates this view's curated field controls from <see cref="Document"/>'s current frontmatter.</summary>
    protected abstract void PopulateStructuredFieldsFromFrontmatter();

    /// <summary>Writes this view's curated field controls' current values back into <see cref="Document"/>'s frontmatter.</summary>
    protected abstract void SyncFrontmatterFromLeftPanelFields();

    /// <summary>Refreshes every curated field control's dimming (default vs. non-default value).</summary>
    protected abstract void UpdateAllFieldDimming();

    protected FrontmatterDocument<TFrontmatter>? Document => this.document;

    /// <summary>
    /// Wraps a batch of curated-field-control writes (from
    /// <see cref="PopulateStructuredFieldsFromFrontmatter"/>) so they don't re-trigger the change
    /// handlers that would otherwise sync them straight back into the frontmatter.
    /// </summary>
    protected void SuppressFieldEvents(Action populateFields)
    {
        this.suppressFieldEvents = true;
        populateFields();
        this.suppressFieldEvents = false;
    }

    // --- Loading -------------------------------------------------------------------------------

    /// <summary>Loads an existing document from disk - called whenever one is selected.</summary>
    internal void LoadDocument(string filePath) => this.LoadInternal(FrontmatterDocument<TFrontmatter>.Load(filePath, this.shape));

    /// <summary>
    /// Starts a blank, not-yet-saved document under <paramref name="root"/> (the personal or a
    /// specific project's root for this document kind) - called by "Add new" on a heading. The
    /// file/folder is only created on the first Save.
    /// </summary>
    internal void LoadNewDocument(string root)
    {
        this.LoadInternal(FrontmatterDocument<TFrontmatter>.CreateNew(root, this.shape));
        this.LeafNameBox.Focus();
    }

    /// <summary>
    /// Called before MainWindow switches to a different document, Context node, or rail section.
    /// Prompts to discard unsaved edits; returns false (caller should stay put) only if the user
    /// declines. Doesn't need to revert this control's own contents on confirmation - per the
    /// existing app-wide convention, the caller only calls this immediately before loading whatever
    /// comes next, which overwrites everything here anyway.
    /// </summary>
    internal bool TryNavigateAway()
    {
        if (!this.IsDirty)
        {
            return true;
        }

        var result = MessageBox.Show(
            Window.GetWindow(this),
            $"Discard unsaved changes to this {this.DocumentNoun}?",
            "Unsaved Changes",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
        {
            return false;
        }

        this.leftPanelDirty = false;
        this.yamlBoxDirty = false;
        return true;
    }

    internal void RefreshTheme()
    {
        this.BodyRenderEditControl.RefreshTheme();
        this.UpdateAllFieldDimming();
    }

    private void LoadInternal(FrontmatterDocument<TFrontmatter> loaded)
    {
        this.document = loaded;
        this.isStructuralMode = loaded.RawFrontmatterBlock is not null;

        this.LeafNameBox.IsReadOnly = !loaded.IsNew;
        this.LeafNameBox.Text = loaded.IsNew ? string.Empty : loaded.LeafName;
        this.HideLeafNameError();

        this.StructuredFieldsHostPanel.IsEnabled = !this.isStructuralMode;
        this.StructuralFallbackNoticeElement.Visibility = this.isStructuralMode ? Visibility.Visible : Visibility.Collapsed;

        this.PopulateStructuredFieldsFromFrontmatter();
        this.RefreshFrontmatterYamlBoxFromDocument();

        this.BodyRenderEditControl.DocumentDisplayName = this.BodyDisplayName;
        this.BodyRenderEditControl.SetOriginalText(loaded.Body, startInEditMode: loaded.IsNew);

        this.leftPanelDirty = false;
        this.yamlBoxDirty = false;
        this.frontmatterYamlValid = true;
        this.UpdateSaveEnabled();
    }

    // --- Left-panel field change handlers -----------------------------------------------------

    protected void OnTextFieldChanging(object sender, TextChangedEventArgs e)
    {
        if (this.suppressFieldEvents)
        {
            return;
        }

        this.leftPanelDirty = true;
        this.UpdateFieldDimming((Control)sender);
        this.SyncFrontmatterFromLeftPanel();
    }

    protected void OnToggleFieldCommitted(object sender, RoutedEventArgs e)
    {
        if (this.suppressFieldEvents)
        {
            return;
        }

        this.leftPanelDirty = true;
        this.UpdateAllFieldDimming();
        this.SyncFrontmatterFromLeftPanel();
    }

    protected void OnFieldCommitted(object sender, SelectionChangedEventArgs e) => this.CommitFieldChange();

    // Editable ComboBoxes (Model) raise neither TextChanged nor SelectionChanged while the user is
    // typing rather than picking an item - KeyUp is what catches that so typed text still syncs
    // immediately, matching every other field.
    protected void OnFieldCommitted(object sender, KeyEventArgs e) => this.CommitFieldChange();

    private void CommitFieldChange()
    {
        if (this.suppressFieldEvents)
        {
            return;
        }

        this.leftPanelDirty = true;
        this.UpdateAllFieldDimming();
        this.SyncFrontmatterFromLeftPanel();
    }

    private void SyncFrontmatterFromLeftPanel()
    {
        if (this.document is null || this.isStructuralMode)
        {
            return;
        }

        // Never overwrite the textarea while the user is actively typing in it - see this
        // class's remarks on the acyclic sync rule.
        if (this.FrontmatterYamlTextBox.IsKeyboardFocusWithin)
        {
            return;
        }

        this.SyncFrontmatterFromLeftPanelFields();

        this.RefreshFrontmatterYamlBoxFromDocument();
        this.UpdateSaveEnabled();
    }

    private void RefreshFrontmatterYamlBoxFromDocument()
    {
        if (this.document is null)
        {
            return;
        }

        var text = this.isStructuralMode
            ? this.document.RawFrontmatterBlock ?? string.Empty
            : this.shape.SerializeBlock(this.document.Frontmatter);

        this.suppressYamlBoxSync = true;
        this.FrontmatterYamlTextBox.Text = text;
        this.suppressYamlBoxSync = false;
    }

    // --- Frontmatter YAML textarea -------------------------------------------------------------

    // Validated and synced into the left panel on every keystroke, not just on blur - as long as
    // the current text parses, the fields to the left reflect it immediately; while it doesn't
    // parse, the left panel just keeps showing its last-known-good values and Save stays blocked
    // (see UpdateSaveEnabled), with the specific error shown live too.
    protected void OnFrontmatterYamlTextChanged(object sender, TextChangedEventArgs e)
    {
        if (this.suppressYamlBoxSync)
        {
            return;
        }

        this.yamlBoxDirty = true;

        if (this.document is null || this.isStructuralMode)
        {
            this.UpdateSaveEnabled();
            return;
        }

        if (!this.shape.TryParseBlock(this.FrontmatterYamlTextBox.Text, out var parsed))
        {
            this.frontmatterYamlValid = false;
            this.ShowFrontmatterYamlError("Invalid YAML - fix this before saving.");
            this.UpdateSaveEnabled();
            return;
        }

        this.frontmatterYamlValid = true;
        this.HideFrontmatterYamlError();

        // The textarea is the source of truth for anything not in the curated fields - a valid
        // edit there replaces the whole mapping, so unrecognized keys the user typed survive.
        this.document.Frontmatter = parsed!;
        this.PopulateStructuredFieldsFromFrontmatter();
        this.UpdateSaveEnabled();
    }

    private void ShowFrontmatterYamlError(string message)
    {
        this.FrontmatterYamlErrorTextBlock.Text = message;
        this.FrontmatterYamlErrorTextBlock.Visibility = Visibility.Visible;
    }

    private void HideFrontmatterYamlError() => this.FrontmatterYamlErrorTextBlock.Visibility = Visibility.Collapsed;

    // --- Leaf name (new documents only) ---------------------------------------------------------

    protected void OnLeafNameTextChanged(object sender, TextChangedEventArgs e)
    {
        if (this.suppressFieldEvents)
        {
            return;
        }

        var sanitized = this.leafNameValidator.Sanitize(this.LeafNameBox.Text);
        if (sanitized != this.LeafNameBox.Text)
        {
            this.suppressFieldEvents = true;
            var caret = this.LeafNameBox.CaretIndex;
            this.LeafNameBox.Text = sanitized;
            this.LeafNameBox.CaretIndex = Math.Min(caret, sanitized.Length);
            this.suppressFieldEvents = false;
        }

        this.HideLeafNameError();
        this.leftPanelDirty = true;
        this.UpdateSaveEnabled();
    }

    private void ShowLeafNameError(string message)
    {
        this.LeafNameErrorText.Text = message;
        this.LeafNameErrorText.Visibility = Visibility.Visible;
    }

    private void HideLeafNameError() => this.LeafNameErrorText.Visibility = Visibility.Collapsed;

    // --- Dimming (default vs. non-default values) ----------------------------------------------

    protected void UpdateFieldDimming(Control control)
    {
        var isDefault = control switch
        {
            ComboBox { IsEditable: true } editableCombo => string.IsNullOrEmpty(editableCombo.Text),
            ComboBox fixedCombo => fixedCombo.SelectedIndex <= 0,
            TextBox textBox => string.IsNullOrEmpty(textBox.Text),
            _ => false,
        };

        control.Foreground = this.ResolveForeground(isDefault);
    }

    protected Brush ResolveForeground(bool isDefault) =>
        (Brush)this.FindResource(isDefault ? "Theme.Brush.SecondaryForeground" : "Theme.Brush.PrimaryForeground");

    // --- Save / dirty state ---------------------------------------------------------------------

    protected void OnBodyRenderEditDirtyChanged(object sender, EventArgs e) => this.UpdateSaveEnabled();

    private void UpdateSaveEnabled()
    {
        if (this.document is null)
        {
            this.SaveButtonControl.IsEnabled = false;
            return;
        }

        var yamlOk = this.isStructuralMode || this.frontmatterYamlValid;
        // A brand-new document has nothing on disk yet, so it's always worth allowing Save once the
        // YAML is valid, even before anything has technically been "changed" from its blank state.
        this.SaveButtonControl.IsEnabled = yamlOk && (this.document.IsNew || this.IsDirty);
    }

    protected void OnSaveClick(object sender, RoutedEventArgs e) => this.Save();

    protected void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control && this.SaveButtonControl.IsEnabled)
        {
            this.Save();
            e.Handled = true;
        }
    }

    private void Save()
    {
        if (this.document is null)
        {
            return;
        }

        string? newLeafName = null;
        if (this.document.IsNew)
        {
            var sanitized = this.leafNameValidator.Sanitize(this.LeafNameBox.Text);
            if (!this.leafNameValidator.TryValidate(sanitized, this.document.Root, out var leafNameError))
            {
                this.ShowLeafNameError(leafNameError!);
                return;
            }

            newLeafName = sanitized;
        }

        try
        {
            if (this.isStructuralMode)
            {
                this.document.SaveRaw(this.FrontmatterYamlTextBox.Text, this.BodyRenderEditControl.Text, newLeafName);
            }
            else
            {
                this.document.Body = this.BodyRenderEditControl.Text;
                this.document.Save(newLeafName);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(Window.GetWindow(this), $"Could not save this {this.DocumentNoun}: {ex.Message}",
                "Save Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        this.LeafNameBox.IsReadOnly = true;
        this.BodyRenderEditControl.MarkSaved();
        this.leftPanelDirty = false;
        this.yamlBoxDirty = false;
        this.UpdateSaveEnabled();
        this.DocumentSaved?.Invoke(this, this.document.FilePath);
    }
}
