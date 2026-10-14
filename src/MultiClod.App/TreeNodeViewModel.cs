using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MultiClod.App.Costs;

namespace MultiClod.App;

/// <summary>
/// Base for a node in the Project/Session tree bound to the TreeView. <see cref="ProjectNodeViewModel"/>
/// and <see cref="SessionNodeViewModel"/> add their own identity and state on top of the shared
/// name/children/parent bookkeeping here.
/// </summary>
public abstract class TreeNodeViewModel : INotifyPropertyChanged
{
    private string name;
    private bool isSelected;
    private bool isExpanded;

    protected TreeNodeViewModel(string name)
    {
        this.name = name;
        this.Children.CollectionChanged += this.OnChildrenChanged;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<TreeNodeViewModel> Children { get; } = new();

    public TreeNodeViewModel? Parent { get; internal set; }

    public string Name
    {
        get => this.name;
        set => this.SetField(ref this.name, value);
    }

    // Bound two-way against TreeViewItem.IsSelected/IsExpanded via MainWindow.xaml's TreeViewItem
    // style, so WPF applies the value whenever the container materializes instead of MainWindow
    // having to poll ItemContainerGenerator for it.
    public bool IsSelected
    {
        get => this.isSelected;
        set => this.SetField(ref this.isSelected, value);
    }

    public bool IsExpanded
    {
        get => this.isExpanded;
        set => this.SetField(ref this.isExpanded, value);
    }

    // Defaults to "no cost data at all" for every node type, including ProjectNodeViewModel - the
    // shared TreeViewItem ControlTemplate binds a CostBadge control's CostText against whatever
    // node is bound (project or session), so a project row needs a safe, always-null answer rather
    // than a binding error. SessionNodeViewModel is the only node type that ever overrides this
    // with real backing state (see its UpdateCostSummary). A null/empty CostBadgeText is itself
    // enough for CostBadge to hide - no separate Has* flag needed.
    internal virtual SessionCostSummary CostSummary => SessionCostSummary.NoData;

    public virtual string? CostBadgeText => SessionCostAggregator.FormatBadge(this.CostSummary);

    // Defaults to false for every node type, including ProjectNodeViewModel - the shared
    // TreeViewItem ControlTemplate binds a worktree glyph against whatever node is bound (project
    // or session), so a project row needs a safe, always-false answer rather than a binding error.
    // SessionNodeViewModel is the only node type that ever overrides this with real backing state
    // (see its UpdateIsWorktree).
    public virtual bool IsWorktree => false;

    // Defaults to null (no glyph) for every node type, including ProjectNodeViewModel - the shared
    // TreeViewItem ControlTemplate binds a model tier glyph against whatever node is bound (project
    // or session), so a project row needs a safe, always-null answer rather than a binding error.
    // SessionNodeViewModel is the only node type that ever overrides this with real backing state
    // (see its UpdateLastModelTier).
    public virtual ModelTier? LastModelTier => null;

    // Per-model "slug: $X.XX" lines, most expensive first, unpriced models last - bound to
    // CostBadge's tooltip so hovering the badge explains what actually contributed to the total.
    public virtual string? CostBreakdownText => SessionCostAggregator.FormatBreakdown(this.CostSummary);

    // Raised (by a session node) when its own cost changes, and re-raised by every ancestor, so a
    // project can refresh its aggregate without depending on Parent being set at the moment a child
    // is added/moved. Listening is hooked per direct child; see OnChildrenChanged.
    internal const string SubtreeCostChangedName = "SubtreeCost";

    // This node's own cost plus every descendant's - what a ProjectNodeViewModel shows as its badge.
    internal SessionCostSummary SubtreeCostSummary =>
        SessionCostAggregator.Combine(this.Children.Select(c => c.SubtreeCostSummary).Prepend(this.OwnCostSummary));

    // Only a session has cost of its own; a project's CostSummary is derived from its subtree.
    internal virtual SessionCostSummary OwnCostSummary => SessionCostSummary.NoData;

    protected virtual void OnSubtreeCostChanged() => this.RaisePropertyChanged(SubtreeCostChangedName);

    private void OnChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
        {
            foreach (TreeNodeViewModel child in e.OldItems)
            {
                child.PropertyChanged -= this.OnChildPropertyChanged;
            }
        }

        if (e.NewItems is not null)
        {
            foreach (TreeNodeViewModel child in e.NewItems)
            {
                child.PropertyChanged += this.OnChildPropertyChanged;
            }
        }

        this.OnSubtreeCostChanged();
    }

    private void OnChildPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is SubtreeCostChangedName or nameof(this.CostSummary))
        {
            this.OnSubtreeCostChanged();
        }
    }

    protected void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value))
        {
            return;
        }

        field = value;
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected void RaisePropertyChanged(string propertyName)
    {
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
