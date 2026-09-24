# src/MultiClod.App/Deeplink/DeeplinkImportWindow.xaml.cs

- DeeplinkImportWindow · class · L16-L132 — public partial class DeeplinkImportWindow : Window
- ViewMode · enum · L18-L22 — private enum ViewMode
- DeeplinkImportWindow · method · L24-L46 — public DeeplinkImportWindow(string source, ClassifiedImportContents contents)
- BuildSessionTree · method · L48-L60 — private static List<DeeplinkSessionTreeItem> BuildSessionTree(IReadOnlyList<DeeplinkImportedSession> sessions)
- OnSessionsModeClicked · method · L62-L62 — private void OnSessionsModeClicked(object sender, RoutedEventArgs e) => this.SetViewMode(ViewMode.Sessions);
- OnOtherFilesModeClicked · method · L64-L64 — private void OnOtherFilesModeClicked(object sender, RoutedEventArgs e) => this.SetViewMode(ViewMode.OtherFiles);
- SetViewMode · method · L66-L70 — private void SetViewMode(ViewMode mode)
- OnSessionTreeSelectedItemChanged · method · L72-L78 — private void OnSessionTreeSelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
- OnOtherFileSelected · method · L80-L86 — private void OnOtherFileSelected(object sender, SelectionChangedEventArgs e)
- OnSessionsTreeMouseRightButtonDown · method · L88-L94 — private void OnSessionsTreeMouseRightButtonDown(object sender, MouseButtonEventArgs e)
- OnSessionsTreeContextMenuOpening · method · L96-L107 — private void OnSessionsTreeContextMenuOpening(object sender, ContextMenuEventArgs e)
- OnOtherFilesListMouseRightButtonDown · method · L109-L116 — private void OnOtherFilesListMouseRightButtonDown(object sender, MouseButtonEventArgs e)
- OnOtherFilesListContextMenuOpening · method · L118-L129 — private void OnOtherFilesListContextMenuOpening(object sender, ContextMenuEventArgs e)
- ExploreTo · method · L131-L131 — private static void ExploreTo(string filePath) => WindowsExplorer.OpenAndSelect(filePath);
