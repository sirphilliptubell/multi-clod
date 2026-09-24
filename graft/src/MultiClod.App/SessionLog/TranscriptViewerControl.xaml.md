# src/MultiClod.App/SessionLog/TranscriptViewerControl.xaml.cs

- TranscriptViewerControl · class · L20-L215 — public partial class TranscriptViewerControl : UserControl
- TranscriptViewerControl · method · L33-L42 — public TranscriptViewerControl()
- ScrollToAndHighlightLine · method · L48-L72 — public void ScrollToAndHighlightLine(int lineOrdinal)
- FlashHighlight · method · L74-L84 — private void FlashHighlight(TranscriptRowViewModel row)
- SetSource · method · L86-L110 — public void SetSource(string? filePath)
- OnTailerStateChanged · method · L112-L120 — private void OnTailerStateChanged(TranscriptTailerState state)
- OnLinesAvailable · method · L122-L125 — private void OnLinesAvailable(IReadOnlyList<string> lines)
- AppendLinesInBatches · method · L130-L152 — private void AppendLinesInBatches(IReadOnlyList<string> lines)
- AppendRow · method · L154-L162 — private void AppendRow(TranscriptRowViewModel row)
- OnAccessProblemChanged · method · L164-L167 — private void OnAccessProblemChanged(bool hasProblem)
- OnRowsScrollChanged · method · L169-L178 — private void OnRowsScrollChanged(object sender, ScrollChangedEventArgs e)
- ShowNewArrivalsBanner · method · L180-L185 — private void ShowNewArrivalsBanner()
- HideNewArrivalsBanner · method · L187-L192 — private void HideNewArrivalsBanner()
- OnNewArrivalsBannerClicked · method · L194-L197 — private void OnNewArrivalsBannerClicked(object sender, MouseButtonEventArgs e)
- OnShowAllEventsChanged · method · L199-L203 — private void OnShowAllEventsChanged(object sender, RoutedEventArgs e)
- FilterRow · method · L205-L206 — private bool FilterRow(object item) =>
- OnCopyEntryJsonExecuted · method · L208-L214 — private void OnCopyEntryJsonExecuted(object sender, ExecutedRoutedEventArgs e)
