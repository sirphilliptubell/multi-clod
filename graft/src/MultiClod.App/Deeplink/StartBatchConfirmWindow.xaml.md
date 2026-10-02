# src/MultiClod.App/Deeplink/StartBatchConfirmWindow.xaml.cs

- StartBatchConfirmWindow · class · L13-L104 — public partial class StartBatchConfirmWindow : Window
- StartBatchConfirmWindow · method · L19-L48 — internal StartBatchConfirmWindow(
- Choice · variable · L51-L51 — internal StartBatchProjectChoice? Choice { get; private set; }
- IsNewProjectSelected · variable · L53-L53 — private bool IsNewProjectSelected => Equals(this.ProjectCombo.SelectedItem, NewProjectEntry);
- OnProjectSelectionChanged · method · L55-L65 — private void OnProjectSelectionChanged(object sender, SelectionChangedEventArgs e)
- OnNewProjectTextChanged · method · L67-L70 — private void OnNewProjectTextChanged(object sender, TextChangedEventArgs e)
- Revalidate · method · L74-L95 — private void Revalidate()
- OnOkClick · method · L97-L103 — private void OnOkClick(object sender, RoutedEventArgs e)
