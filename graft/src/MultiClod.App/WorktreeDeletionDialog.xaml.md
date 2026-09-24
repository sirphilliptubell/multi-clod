# src/MultiClod.App/WorktreeDeletionDialog.xaml.cs

- WorktreeDeletionDialog · class · L18-L215 — public partial class WorktreeDeletionDialog : Window
- TortoiseGitInstalled · variable · L32-L32 — internal bool TortoiseGitInstalled { get; }
- WorktreeDeletionDialog · method · L56-L77 — internal WorktreeDeletionDialog(
- ApplyStatus · method · L86-L133 — internal void ApplyStatus(
- BeginRefresh · method · L140-L144 — internal void BeginRefresh()
- EndRefresh · method · L146-L150 — internal void EndRefresh()
- DeleteWorktree · variable · L156-L156 — public bool DeleteWorktree => this.DeleteWorktreeCheckBox.IsChecked == true;
- OnOpenExplorerClick · method · L158-L158 — private void OnOpenExplorerClick(object sender, RoutedEventArgs e) => WindowsExplorer.OpenFolder(this.worktreePath);
- OnRowOpenExplorerClick · method · L160-L166 — private void OnRowOpenExplorerClick(object sender, RoutedEventArgs e)
- OnDiffClick · method · L168-L168 — private void OnDiffClick(object sender, RoutedEventArgs e) => this.tortoiseGitService.OpenDiff(this.worktreePath);
- OnRowDiffClick · method · L170-L176 — private void OnRowDiffClick(object sender, RoutedEventArgs e)
- OnDeleteWorktreeCheckedChanged · method · L178-L178 — private void OnDeleteWorktreeCheckedChanged(object sender, RoutedEventArgs e) => this.UpdateGateState();
- OnRequireCleanCheckedChanged · method · L180-L180 — private void OnRequireCleanCheckedChanged(object sender, RoutedEventArgs e) => this.UpdateGateState();
- OnOkClick · method · L182-L182 — private void OnOkClick(object sender, RoutedEventArgs e) => this.DialogResult = true;
- OnRefreshClick · method · L184-L184 — private void OnRefreshClick(object sender, RoutedEventArgs e) => this.RefreshRequested?.Invoke(this, EventArgs.Empty);
- UpdateGateState · method · L193-L214 — private void UpdateGateState()
