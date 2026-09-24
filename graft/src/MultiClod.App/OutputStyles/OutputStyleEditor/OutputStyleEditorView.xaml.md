# src/MultiClod.App/OutputStyles/OutputStyleEditor/OutputStyleEditorView.xaml.cs

- OutputStyleEditorView · class · L17-L91 — internal partial class OutputStyleEditorView : OutputStyleEditorViewBase
- OutputStyleEditorView · method · L29-L33 — public OutputStyleEditorView()
- LeafNameBox · variable · L35-L35 — protected override TextBox LeafNameBox => this.FileNameBox;
- LeafNameErrorText · variable · L37-L37 — protected override TextBlock LeafNameErrorText => this.FileNameErrorText;
- FrontmatterYamlTextBox · variable · L39-L39 — protected override TextBox FrontmatterYamlTextBox => this.FrontmatterYamlBox;
- FrontmatterYamlErrorTextBlock · variable · L41-L41 — protected override TextBlock FrontmatterYamlErrorTextBlock => this.FrontmatterYamlErrorText;
- StructuredFieldsHostPanel · variable · L43-L43 — protected override Panel StructuredFieldsHostPanel => this.StructuredFieldsPanel;
- StructuralFallbackNoticeElement · variable · L45-L45 — protected override UIElement StructuralFallbackNoticeElement => this.StructuralFallbackNotice;
- SaveButtonControl · variable · L47-L47 — protected override Button SaveButtonControl => this.SaveButton;
- BodyRenderEditControl · variable · L49-L49 — protected override MarkdownRenderEditControl BodyRenderEditControl => this.BodyRenderEdit;
- DocumentNoun · variable · L51-L51 — protected override string DocumentNoun => "output style";
- BodyDisplayName · variable · L53-L53 — protected override string BodyDisplayName => "this output style's body";
- PopulateStructuredFieldsFromFrontmatter · method · L55-L72 — protected override void PopulateStructuredFieldsFromFrontmatter()
- SyncFrontmatterFromLeftPanelFields · method · L74-L80 — protected override void SyncFrontmatterFromLeftPanelFields()
- UpdateAllFieldDimming · method · L82-L90 — protected override void UpdateAllFieldDimming()
