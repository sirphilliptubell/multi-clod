# src/MultiClod.App/ClaudeSettings/AutoModeListEditor.xaml.cs

- AutoModeEntryEdit · class · L8-L8 — internal sealed record AutoModeEntryEdit(int Index, string OldText, string NewText);
- AutoModeListEditor · class · L15-L134 — internal sealed partial class AutoModeListEditor : UserControl
- AutoModeListEditor · method · L21-L24 — public AutoModeListEditor()
- Kind · variable · L26-L26 — public AutoModeListKind Kind { get; set; }
- Title · variable · L28-L31 — public string Title
- Description · variable · L33-L36 — public string Description
- Show · method · L46-L61 — public void Show(AutoModeList list)
- OnDefaultsToggleChanged · method · L64-L70 — private void OnDefaultsToggleChanged(object sender, RoutedEventArgs e)
- OnAddClick · method · L72-L75 — private void OnAddClick(object sender, RoutedEventArgs e)
- OnAddBoxKeyDown · method · L77-L84 — private void OnAddBoxKeyDown(object sender, KeyEventArgs e)
- CommitAdd · method · L86-L93 — private void CommitAdd()
- OnRemoveClick · method · L95-L101 — private void OnRemoveClick(object sender, RoutedEventArgs e)
- OnEntryPreviewKeyDown · method · L103-L119 — private void OnEntryPreviewKeyDown(object sender, KeyEventArgs e)
- OnEntryLostFocus · method · L121-L133 — private void OnEntryLostFocus(object sender, KeyboardFocusChangedEventArgs e)
