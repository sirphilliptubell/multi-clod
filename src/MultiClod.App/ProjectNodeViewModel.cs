using MultiClod.App.Costs;
namespace MultiClod.App;

/// <summary>
/// A name-only container - never nests, only ever appears at the tree's root. "Uncategorized" is
/// a reserved name for a system-managed instance of this same type (created/removed automatically
/// by <see cref="SessionTreeController"/>), not a distinct subclass.
/// </summary>
public sealed class ProjectNodeViewModel : TreeNodeViewModel
{
    public const string UncategorizedName = "Uncategorized";

    public ProjectNodeViewModel(Guid id, string name)
        : base(name)
    {
        this.Id = id;
    }

    public Guid Id { get; }

    // A project shows the aggregate of every session beneath it, however deeply nested.
    internal override SessionCostSummary CostSummary => this.SubtreeCostSummary;

    protected override void OnSubtreeCostChanged()
    {
        base.OnSubtreeCostChanged();
        this.RaisePropertyChanged(nameof(this.CostSummary));
        this.RaisePropertyChanged(nameof(this.CostBadgeText));
        this.RaisePropertyChanged(nameof(this.CostBreakdownText));
    }

    public bool IsUncategorized => string.Equals(this.Name, UncategorizedName, StringComparison.OrdinalIgnoreCase);
}
