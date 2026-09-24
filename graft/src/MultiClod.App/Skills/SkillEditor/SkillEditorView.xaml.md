# src/MultiClod.App/Skills/SkillEditor/SkillEditorView.xaml.cs

- SkillEditorView · class · L18-L136 — internal partial class SkillEditorView : SkillEditorViewBase
- SkillEditorView · method · L34-L39 — public SkillEditorView()
- LeafNameBox · variable · L41-L41 — protected override TextBox LeafNameBox => this.FolderNameBox;
- LeafNameErrorText · variable · L43-L43 — protected override TextBlock LeafNameErrorText => this.FolderNameErrorText;
- FrontmatterYamlTextBox · variable · L45-L45 — protected override TextBox FrontmatterYamlTextBox => this.FrontmatterYamlBox;
- FrontmatterYamlErrorTextBlock · variable · L47-L47 — protected override TextBlock FrontmatterYamlErrorTextBlock => this.FrontmatterYamlErrorText;
- StructuredFieldsHostPanel · variable · L49-L49 — protected override Panel StructuredFieldsHostPanel => this.StructuredFieldsPanel;
- StructuralFallbackNoticeElement · variable · L51-L51 — protected override UIElement StructuralFallbackNoticeElement => this.StructuralFallbackNotice;
- SaveButtonControl · variable · L53-L53 — protected override Button SaveButtonControl => this.SaveButton;
- BodyRenderEditControl · variable · L55-L55 — protected override MarkdownRenderEditControl BodyRenderEditControl => this.BodyRenderEdit;
- DocumentNoun · variable · L57-L57 — protected override string DocumentNoun => "skill";
- BodyDisplayName · variable · L59-L59 — protected override string BodyDisplayName => "this skill's body";
- PopulateStructuredFieldsFromFrontmatter · method · L61-L85 — protected override void PopulateStructuredFieldsFromFrontmatter()
- SyncFrontmatterFromLeftPanelFields · method · L87-L100 — protected override void SyncFrontmatterFromLeftPanelFields()
- UpdateAllFieldDimming · method · L102-L115 — protected override void UpdateAllFieldDimming()
- SelectEffort · method · L117-L129 — private void SelectEffort(string? effort)
- GetSelectedEffort · method · L131-L132 — private string? GetSelectedEffort() =>
- SplitToolsList · method · L134-L135 — private static IReadOnlyList<string> SplitToolsList(string text) =>
