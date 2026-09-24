# src/MultiClod.App/TreeNodeViewModel.cs

- TreeNodeViewModel · class · L13-L94 — public abstract class TreeNodeViewModel : INotifyPropertyChanged
- TreeNodeViewModel · method · L19-L22 — protected TreeNodeViewModel(string name)
- Children · variable · L26-L26 — public ObservableCollection<TreeNodeViewModel> Children { get; } = new();
- Parent · variable · L28-L28 — public TreeNodeViewModel? Parent { get; internal set; }
- Name · variable · L30-L34 — public string Name
- IsSelected · variable · L39-L43 — public bool IsSelected
- IsExpanded · variable · L45-L49 — public bool IsExpanded
- CostSummary · variable · L57-L57 — internal virtual SessionCostSummary CostSummary => SessionCostSummary.NoData;
- CostBadgeText · variable · L59-L59 — public virtual string? CostBadgeText => SessionCostAggregator.FormatBadge(this.CostSummary);
- IsWorktree · variable · L66-L66 — public virtual bool IsWorktree => false;
- LastModelTier · variable · L73-L73 — public virtual ModelTier? LastModelTier => null;
- CostBreakdownText · variable · L77-L77 — public virtual string? CostBreakdownText => SessionCostAggregator.FormatBreakdown(this.CostSummary);
- SetField · method · L79-L88 — protected void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
- RaisePropertyChanged · method · L90-L93 — protected void RaisePropertyChanged(string propertyName)
