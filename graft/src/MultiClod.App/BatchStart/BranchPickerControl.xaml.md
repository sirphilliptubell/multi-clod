# src/MultiClod.App/BatchStart/BranchPickerControl.xaml.cs

- BranchPickerControl · class · L20-L115 — public partial class BranchPickerControl : UserControl
- BranchPickerControl · method · L38-L41 — public BranchPickerControl()
- Branches · variable · L43-L47 — public IEnumerable<string> Branches
- IsRepo · variable · L49-L53 — public bool IsRepo
- SelectedBranch · variable · L55-L59 — public string SelectedBranch
- OnBranchesChanged · method · L61-L64 — private static void OnBranchesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
- OnIsRepoChanged · method · L66-L72 — private static void OnIsRepoChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
- OnSelectedBranchChanged · method · L74-L85 — private static void OnSelectedBranchChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
- RefreshBranchList · method · L87-L96 — private void RefreshBranchList()
- FilterBranch · method · L98-L99 — private bool FilterBranch(object item) =>
- OnBranchComboTextChanged · method · L101-L114 — private void OnBranchComboTextChanged(object sender, TextChangedEventArgs e)
