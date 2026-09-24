# src/MultiClod.App/AddSessionDialog.xaml.cs

- AddSessionDialog · class · L24-L375 — public partial class AddSessionDialog : Window
- AddSessionDialog · method · L73-L89 — public AddSessionDialog(string defaultFolder, bool useWorktreeByDefault, bool checkoutSubmodulesByDefault, bool checkoutSubmodulesRecursivelyByDefault, string? worktreeRootFolder)
- Intent · variable · L93-L93 — public AddSessionIntent? Intent { get; private set; }
- SetFolder · method · L95-L107 — private void SetFolder(string folder)
- UpdateWorktreeSection · method · L114-L140 — private void UpdateWorktreeSection(string folder)
- ResizeToContent · method · L149-L153 — private void ResizeToContent()
- RefreshBranches · method · L155-L183 — private void RefreshBranches(string repoRoot)
- FilterBranch · method · L185-L189 — private bool FilterBranch(object item)
- OnBranchComboTextChanged · method · L196-L210 — private void OnBranchComboTextChanged(object sender, TextChangedEventArgs e)
- OnNameTextChanged · method · L212-L221 — private void OnNameTextChanged(object sender, TextChangedEventArgs e)
- UpdateWorktreeNameFromSessionName · method · L228-L238 — private void UpdateWorktreeNameFromSessionName()
- OnWorktreeNameTextChanged · method · L240-L248 — private void OnWorktreeNameTextChanged(object sender, TextChangedEventArgs e)
- OnBrowseFolderClick · method · L250-L266 — private void OnBrowseFolderClick(object sender, RoutedEventArgs e)
- OnWorktreeCheckedChanged · method · L268-L282 — private void OnWorktreeCheckedChanged(object sender, RoutedEventArgs e)
- OnCheckoutSubmodulesCheckedChanged · method · L284-L290 — private void OnCheckoutSubmodulesCheckedChanged(object sender, RoutedEventArgs e)
- OnAddClick · method · L299-L368 — private void OnAddClick(object sender, RoutedEventArgs e)
- ShowError · method · L370-L374 — private void ShowError(string message)
