# src/MultiClod.App/AddSessionDialog.xaml.cs

- AddSessionDialog · class · L24-L368 — public partial class AddSessionDialog : Window
- AddSessionDialog · method · L68-L83 — public AddSessionDialog(string defaultFolder, bool useWorktreeByDefault, bool checkoutSubmodulesByDefault, bool checkoutSubmodulesRecursivelyByDefault)
- Intent · variable · L87-L87 — public AddSessionIntent? Intent { get; private set; }
- SetFolder · method · L89-L101 — private void SetFolder(string folder)
- UpdateWorktreeSection · method · L108-L134 — private void UpdateWorktreeSection(string folder)
- ResizeToContent · method · L143-L147 — private void ResizeToContent()
- RefreshBranches · method · L149-L177 — private void RefreshBranches(string repoRoot)
- FilterBranch · method · L179-L183 — private bool FilterBranch(object item)
- OnBranchComboTextChanged · method · L190-L204 — private void OnBranchComboTextChanged(object sender, TextChangedEventArgs e)
- OnNameTextChanged · method · L206-L215 — private void OnNameTextChanged(object sender, TextChangedEventArgs e)
- UpdateWorktreeNameFromSessionName · method · L222-L232 — private void UpdateWorktreeNameFromSessionName()
- OnWorktreeNameTextChanged · method · L234-L242 — private void OnWorktreeNameTextChanged(object sender, TextChangedEventArgs e)
- OnBrowseFolderClick · method · L244-L260 — private void OnBrowseFolderClick(object sender, RoutedEventArgs e)
- OnWorktreeCheckedChanged · method · L262-L276 — private void OnWorktreeCheckedChanged(object sender, RoutedEventArgs e)
- OnCheckoutSubmodulesCheckedChanged · method · L278-L284 — private void OnCheckoutSubmodulesCheckedChanged(object sender, RoutedEventArgs e)
- OnAddClick · method · L293-L361 — private void OnAddClick(object sender, RoutedEventArgs e)
- ShowError · method · L363-L367 — private void ShowError(string message)
