using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MultiClod.App.Frontmatter;
using MultiClod.App.MarkdownEditor;

namespace MultiClod.App.Skills.SkillEditor;

/// <summary>
/// Structured-fields-on-the-left, raw-YAML-plus-body-on-the-right editor for a SKILL.md - replaces
/// MarkdownEditorView for skills specifically, wherever a skill is selected (Skills\SkillsList or
/// SessionSkillsList) or newly created ("Add new" on a Skills heading). Everything about the
/// dirty-tracking/sync/save state machine is shared with OutputStyles.OutputStyleEditor.
/// OutputStyleEditorView via Frontmatter.FrontmatterEditorViewBase; this class supplies only the
/// skill-specific curated field list and its control accessors.
/// </summary>
internal partial class SkillEditorView : SkillEditorViewBase
{
    private static readonly FrontmatterDocumentShape<SkillFrontmatter> DocumentShape = new(
        Factory: m => new SkillFrontmatter(m),
        CreateEmptyFrontmatter: SkillFrontmatter.CreateEmpty,
        ComposeFilePath: (root, leafName) => Path.Combine(root, leafName, SkillDiscoveryService.SkillFileName),
        DecomposeFilePath: filePath =>
        {
            var folderPath = Path.GetDirectoryName(filePath)!;
            return (Path.GetDirectoryName(folderPath)!, Path.GetFileName(folderPath));
        },
        SerializeBlock: SkillFrontmatterYaml.SerializeBlock,
        TryParseBlock: SkillFrontmatterYaml.TryParseBlock);

    private static readonly LeafNameValidator LeafNameValidator = new(SkillFolderNameValidator.Sanitize, SkillFolderNameValidator.TryValidate);

    public SkillEditorView()
        : base(DocumentShape, LeafNameValidator)
    {
        this.InitializeComponent();
        this.ModelCombo.ItemsSource = KnownModelAliases.Values;
    }

    protected override TextBox LeafNameBox => this.FolderNameBox;

    protected override TextBlock LeafNameErrorText => this.FolderNameErrorText;

    protected override TextBox FrontmatterYamlTextBox => this.FrontmatterYamlBox;

    protected override TextBlock FrontmatterYamlErrorTextBlock => this.FrontmatterYamlErrorText;

    protected override Panel StructuredFieldsHostPanel => this.StructuredFieldsPanel;

    protected override UIElement StructuralFallbackNoticeElement => this.StructuralFallbackNotice;

    protected override Button SaveButtonControl => this.SaveButton;

    protected override MarkdownRenderEditControl BodyRenderEditControl => this.BodyRenderEdit;

    protected override string DocumentNoun => "skill";

    protected override string BodyDisplayName => "this skill's body";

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
            this.WhenToUseBox.Text = frontmatter.WhenToUse ?? string.Empty;
            this.ArgumentHintBox.Text = frontmatter.ArgumentHint ?? string.Empty;
            this.DisableModelInvocationToggle.IsChecked = frontmatter.DisableModelInvocation;
            this.UserInvocableToggle.IsChecked = frontmatter.UserInvocable;
            this.AllowedToolsBox.Text = string.Join(' ', frontmatter.AllowedTools);
            this.DisallowedToolsBox.Text = string.Join(' ', frontmatter.DisallowedTools);
            this.ModelCombo.Text = frontmatter.Model ?? string.Empty;
            this.SelectEffort(frontmatter.Effort);
        });

        this.UpdateAllFieldDimming();
    }

    protected override void SyncFrontmatterFromLeftPanelFields()
    {
        var frontmatter = this.Document!.Frontmatter;
        frontmatter.SetName(this.NameBox.Text);
        frontmatter.SetDescription(this.DescriptionBox.Text);
        frontmatter.SetWhenToUse(this.WhenToUseBox.Text);
        frontmatter.SetArgumentHint(this.ArgumentHintBox.Text);
        frontmatter.SetDisableModelInvocation(this.DisableModelInvocationToggle.IsChecked == true);
        frontmatter.SetUserInvocable(this.UserInvocableToggle.IsChecked == true);
        frontmatter.SetAllowedTools(SplitToolsList(this.AllowedToolsBox.Text));
        frontmatter.SetDisallowedTools(SplitToolsList(this.DisallowedToolsBox.Text));
        frontmatter.SetModel(this.ModelCombo.Text);
        frontmatter.SetEffort(this.GetSelectedEffort());
    }

    protected override void UpdateAllFieldDimming()
    {
        foreach (var control in new Control[]
                 {
                     this.NameBox, this.DescriptionBox, this.WhenToUseBox, this.ArgumentHintBox,
                     this.AllowedToolsBox, this.DisallowedToolsBox, this.ModelCombo, this.EffortCombo,
                 })
        {
            this.UpdateFieldDimming(control);
        }

        this.DisableModelInvocationLabel.Foreground = this.ResolveForeground(isDefault: this.DisableModelInvocationToggle.IsChecked != true);
        this.UserInvocableLabel.Foreground = this.ResolveForeground(isDefault: this.UserInvocableToggle.IsChecked == true);
    }

    private void SelectEffort(string? effort)
    {
        foreach (var item in this.EffortCombo.Items)
        {
            if (item is ComboBoxItem { Content: string content } && string.Equals(content, effort ?? string.Empty, StringComparison.OrdinalIgnoreCase))
            {
                this.EffortCombo.SelectedItem = item;
                return;
            }
        }

        this.EffortCombo.SelectedIndex = 0;
    }

    private string? GetSelectedEffort() =>
        this.EffortCombo.SelectedItem is ComboBoxItem { Content: string { Length: > 0 } content } ? content : null;

    private static IReadOnlyList<string> SplitToolsList(string text) =>
        text.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
