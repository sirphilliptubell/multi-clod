using System.IO;
using System.Windows;
using System.Windows.Controls;
using MultiClod.App.Frontmatter;
using MultiClod.App.MarkdownEditor;

namespace MultiClod.App.OutputStyles.OutputStyleEditor;

/// <summary>
/// Structured-fields-on-the-left, raw-YAML-plus-body-on-the-right editor for an output-style
/// Markdown file - replaces MarkdownEditorView for output styles specifically, wherever one is
/// selected (OutputStylesList or SessionOutputStylesList) or newly created ("Add new" on an Output
/// Styles heading). Everything about the dirty-tracking/sync/save state machine is shared with
/// Skills.SkillEditor.SkillEditorView via Frontmatter.FrontmatterEditorViewBase; this class
/// supplies only the output-style-specific curated field list and its control accessors.
/// </summary>
internal partial class OutputStyleEditorView : OutputStyleEditorViewBase
{
    private static readonly FrontmatterDocumentShape<OutputStyleFrontmatter> DocumentShape = new(
        Factory: m => new OutputStyleFrontmatter(m),
        CreateEmptyFrontmatter: OutputStyleFrontmatter.CreateEmpty,
        ComposeFilePath: (root, leafName) => Path.Combine(root, leafName + OutputStyleDiscoveryService.OutputStyleFileExtension),
        DecomposeFilePath: filePath => (Path.GetDirectoryName(filePath)!, Path.GetFileNameWithoutExtension(filePath)),
        SerializeBlock: OutputStyleFrontmatterYaml.SerializeBlock,
        TryParseBlock: OutputStyleFrontmatterYaml.TryParseBlock);

    private static readonly LeafNameValidator LeafNameValidator = new(OutputStyleFileNameValidator.Sanitize, OutputStyleFileNameValidator.TryValidate);

    public OutputStyleEditorView()
        : base(DocumentShape, LeafNameValidator)
    {
        this.InitializeComponent();
    }

    protected override TextBox LeafNameBox => this.FileNameBox;

    protected override TextBlock LeafNameErrorText => this.FileNameErrorText;

    protected override TextBox FrontmatterYamlTextBox => this.FrontmatterYamlBox;

    protected override TextBlock FrontmatterYamlErrorTextBlock => this.FrontmatterYamlErrorText;

    protected override Panel StructuredFieldsHostPanel => this.StructuredFieldsPanel;

    protected override UIElement StructuralFallbackNoticeElement => this.StructuralFallbackNotice;

    protected override Button SaveButtonControl => this.SaveButton;

    protected override MarkdownRenderEditControl BodyRenderEditControl => this.BodyRenderEdit;

    protected override string DocumentNoun => "output style";

    protected override string BodyDisplayName => "this output style's body";

    protected override void PopulateStructuredFieldsFromFrontmatter()
    {
        if (this.Document is null)
        {
            return;
        }

        var frontmatter = this.Document.Frontmatter;

        this.SuppressFieldEvents(() =>
        {
            this.NameBox.Text = frontmatter.Name ?? string.Empty;
            this.DescriptionBox.Text = frontmatter.Description ?? string.Empty;
            this.KeepCodingInstructionsToggle.IsChecked = frontmatter.KeepCodingInstructions;
        });

        this.UpdateAllFieldDimming();
    }

    protected override void SyncFrontmatterFromLeftPanelFields()
    {
        var frontmatter = this.Document!.Frontmatter;
        frontmatter.SetName(this.NameBox.Text);
        frontmatter.SetDescription(this.DescriptionBox.Text);
        frontmatter.SetKeepCodingInstructions(this.KeepCodingInstructionsToggle.IsChecked == true);
    }

    protected override void UpdateAllFieldDimming()
    {
        foreach (var control in new Control[] { this.NameBox, this.DescriptionBox })
        {
            this.UpdateFieldDimming(control);
        }

        this.KeepCodingInstructionsLabel.Foreground = this.ResolveForeground(isDefault: this.KeepCodingInstructionsToggle.IsChecked != true);
    }
}
