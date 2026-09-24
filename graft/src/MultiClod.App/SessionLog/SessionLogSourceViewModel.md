# src/MultiClod.App/SessionLog/SessionLogSourceViewModel.cs

- SessionLogSourceViewModel · class · L13-L47 — public sealed class SessionLogSourceViewModel : INotifyPropertyChanged
- SessionLogSourceViewModel · method · L17-L22 — public SessionLogSourceViewModel(string displayName, string filePath, DateTime createdAtUtc)
- DisplayName · variable · L26-L26 — public string DisplayName { get; }
- FilePath · variable · L28-L28 — public string FilePath { get; }
- CreatedAtUtc · variable · L30-L30 — public DateTime CreatedAtUtc { get; }
- CostSummary · variable · L32-L32 — internal SessionCostSummary CostSummary => this.costSummary;
- CostBadgeText · variable · L34-L34 — public string? CostBadgeText => SessionCostAggregator.FormatBadge(this.costSummary);
- CostBreakdownText · variable · L38-L38 — public string? CostBreakdownText => SessionCostAggregator.FormatBreakdown(this.costSummary);
- UpdateCostSummary · method · L40-L46 — internal void UpdateCostSummary(SessionCostSummary summary)
