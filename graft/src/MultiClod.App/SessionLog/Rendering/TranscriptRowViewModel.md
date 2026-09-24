# src/MultiClod.App/SessionLog/Rendering/TranscriptRowViewModel.cs

- TranscriptRowViewModel · class · L12-L102 — public abstract class TranscriptRowViewModel : INotifyPropertyChanged
- TranscriptRowViewModel · method · L19-L23 — protected TranscriptRowViewModel(TranscriptRowCategory category, DateTimeOffset? timestamp)
- Category · variable · L27-L27 — public TranscriptRowCategory Category { get; }
- Timestamp · variable · L29-L29 — public DateTimeOffset? Timestamp { get; }
- SourceLineOrdinal · variable · L35-L35 — public int SourceLineOrdinal { get; internal set; }
- IsFlashHighlighted · variable · L39-L43 — public bool IsFlashHighlighted
- SummaryText · variable · L45-L45 — public abstract string SummaryText { get; }
- ExpandedBodyText · variable · L51-L51 — public abstract string ExpandedBodyText { get; }
- CopyableJson · variable · L55-L55 — public abstract string CopyableJson { get; }
- IsExpanded · variable · L57-L61 — public bool IsExpanded
- IsSourceExpanded · variable · L63-L67 — public bool IsSourceExpanded
- LineCostText · variable · L69-L69 — public string? LineCostText => this.lineCost.ToDisplayText();
- AssignLineCost · method · L74-L78 — internal void AssignLineCost(LineCostDisplay cost)
- RaiseContentChanged · method · L82-L87 — protected void RaiseContentChanged()
- RaisePropertyChanged · method · L89-L90 — protected void RaisePropertyChanged(string propertyName) =>
- SetField · method · L92-L101 — private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
