# src/MultiClod.App/WorktreeDeletionDialog.xaml.cs

- WorktreeDeletionDialog · class · L20-L221 — public partial class WorktreeDeletionDialog : Window
- TortoiseGitInstalled · variable · L35-L35 — internal bool TortoiseGitInstalled { get; }
- WorktreeDeletionDialog · method · L56-L80 — internal WorktreeDeletionDialog(
- ApplyStatus · method · L89-L136 — internal void ApplyStatus(
- BeginRefresh · method · L143-L147 — internal void BeginRefresh()
- EndRefresh · method · L149-L153 — internal void EndRefresh()
- DeleteWorktree · variable · L159-L159 — public bool DeleteWorktree => this.DeleteWorktreeCheckBox.IsChecked == true;
- OnOpenExplorerClick · method · L161-L161 — private void OnOpenExplorerClick(object sender, RoutedEventArgs e) => WindowsExplorer.OpenFolder(this.worktreePath);
- OnRowOpenExplorerClick · method · L163-L169 — private void OnRowOpenExplorerClick(object sender, RoutedEventArgs e)
- OnDiffClick · method · L173-L174 — private async void OnDiffClick(object sender, RoutedEventArgs e) =>
- OnRowDiffClick · method · L176-L182 — private async void OnRowDiffClick(object sender, RoutedEventArgs e)
- OnDeleteWorktreeCheckedChanged · method · L184-L184 — private void OnDeleteWorktreeCheckedChanged(object sender, RoutedEventArgs e) => this.UpdateGateState();
- OnRequireCleanCheckedChanged · method · L186-L186 — private void OnRequireCleanCheckedChanged(object sender, RoutedEventArgs e) => this.UpdateGateState();
- OnOkClick · method · L188-L188 — private void OnOkClick(object sender, RoutedEventArgs e) => this.DialogResult = true;
- OnRefreshClick · method · L190-L190 — private void OnRefreshClick(object sender, RoutedEventArgs e) => this.RefreshRequested?.Invoke(this, EventArgs.Empty);
- UpdateGateState · method · L199-L220 — private void UpdateGateState()
