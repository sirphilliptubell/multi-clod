# src/MultiClod.App/MarkdownEditor/MarkdownEditorView.xaml.cs

- MarkdownEditorView · class · L15-L119 — public partial class MarkdownEditorView : UserControl
- MarkdownEditorView · method · L21-L25 — public MarkdownEditorView()
- IsDirty · variable · L27-L27 — public bool IsDirty => this.RenderEdit.IsDirty;
- LoadDocument · method · L35-L56 — internal void LoadDocument(MarkdownEditorTarget target)
- TryNavigateAway · method · L63-L63 — internal bool TryNavigateAway() => this.RenderEdit.ConfirmDiscardIfDirty();
- RefreshTheme · method · L69-L69 — internal void RefreshTheme() => this.RenderEdit.RefreshTheme();
- OnRenderEditDirtyChanged · method · L77-L78 — private void OnRenderEditDirtyChanged(object sender, EventArgs e) =>
- OnRenderEditEditModeChanged · method · L80-L81 — private void OnRenderEditEditModeChanged(object sender, EventArgs e) =>
- OnSaveClick · method · L83-L83 — private void OnSaveClick(object sender, RoutedEventArgs e) => this.Save();
- OnPreviewKeyDown · method · L85-L92 — private void OnPreviewKeyDown(object sender, KeyEventArgs e)
- Save · method · L94-L118 — private void Save()
