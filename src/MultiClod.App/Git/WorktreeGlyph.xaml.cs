using System.Windows;
using System.Windows.Controls;

namespace MultiClod.App.Git;

/// <summary>
/// A faded tree glyph shown next to a session's cost badge in the tree when its working directory
/// is a linked git worktree - see WorktreeGlyphDisplaySettings for the app-wide setting gating it.
/// Mirrors Costs\CostBadge's split: the visual (icon, opacity, tooltip) lives here, positioning
/// stays with each caller.
/// </summary>
public partial class WorktreeGlyph : UserControl
{
    public static readonly DependencyProperty IsWorktreeProperty =
        DependencyProperty.Register(nameof(IsWorktree), typeof(bool), typeof(WorktreeGlyph), new PropertyMetadata(false));

    public WorktreeGlyph()
    {
        this.InitializeComponent();
    }

    public bool IsWorktree
    {
        get => (bool)this.GetValue(IsWorktreeProperty);
        set => this.SetValue(IsWorktreeProperty, value);
    }
}
