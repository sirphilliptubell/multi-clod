using MultiClod.App.Costs;

namespace MultiClod.App;

/// <summary>
/// The system-managed "Archive" child of a <see cref="ProjectNodeViewModel"/> - never a root node,
/// at most one per project, created on demand by <see cref="SessionTreeController.ArchiveSession"/>.
/// Holds stopped sessions (with whatever nesting they had) so their cost still rolls up into the
/// project's badge without cluttering the live part of the tree. Always starts collapsed.
/// </summary>
public sealed class ArchiveNodeViewModel : TreeNodeViewModel
{
    public const string ArchiveName = "Archive";

    public ArchiveNodeViewModel()
        : base(ArchiveName)
    {
    }

    internal override SessionCostSummary CostSummary => this.SubtreeCostSummary;

    protected override void OnSubtreeCostChanged()
    {
        base.OnSubtreeCostChanged();
        this.RaisePropertyChanged(nameof(this.CostSummary));
        this.RaisePropertyChanged(nameof(this.CostBadgeText));
        this.RaisePropertyChanged(nameof(this.CostBreakdownText));
    }

    /// <summary>True if <paramref name="node"/> is an archive or sits anywhere beneath one.</summary>
    public static bool IsInsideArchive(TreeNodeViewModel node)
    {
        for (var current = node; current is not null; current = current.Parent)
        {
            if (current is ArchiveNodeViewModel)
            {
                return true;
            }
        }

        return false;
    }
}
