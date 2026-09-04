namespace MultiClod.App.Undo;

/// <summary>
/// Reparents/reorders a node and captures enough state (old parent, old sibling index) to put it
/// back exactly where it was, including resurrecting Uncategorized if the move emptied it - see
/// SessionTreeController.EnsureUncategorizedPresentIfNeeded.
/// </summary>
public sealed class MoveTreeEdit : IReversibleTreeEdit
{
    private readonly SessionTreeController controller;
    private readonly TreeNodeViewModel node;
    private readonly TreeNodeViewModel? oldParent;
    private readonly int oldIndex;
    private readonly TreeNodeViewModel? newParent;
    private readonly int newIndex;

    private MoveTreeEdit(
        SessionTreeController controller,
        TreeNodeViewModel node,
        TreeNodeViewModel? oldParent,
        int oldIndex,
        TreeNodeViewModel? newParent,
        int newIndex)
    {
        this.controller = controller;
        this.node = node;
        this.oldParent = oldParent;
        this.oldIndex = oldIndex;
        this.newParent = newParent;
        this.newIndex = newIndex;
    }

    /// <summary>Captures node's current position, then performs the move.</summary>
    public static MoveTreeEdit Apply(SessionTreeController controller, TreeNodeViewModel node, TreeNodeViewModel? newParent, int newIndex)
    {
        var oldParent = node.Parent;
        var oldSiblings = oldParent?.Children ?? controller.RootNodes;
        var oldIndex = oldSiblings.IndexOf(node);

        controller.MoveTo(node, newParent, newIndex);
        controller.RemoveUncategorizedIfEmpty(oldParent);
        controller.ScheduleSave();

        return new MoveTreeEdit(controller, node, oldParent, oldIndex, newParent, newIndex);
    }

    public void Undo()
    {
        this.controller.EnsureUncategorizedPresentIfNeeded(this.oldParent);
        this.controller.MoveTo(this.node, this.oldParent, this.oldIndex);
        this.controller.RemoveUncategorizedIfEmpty(this.newParent);
        this.controller.ScheduleSave();
    }

    public void Redo()
    {
        this.controller.EnsureUncategorizedPresentIfNeeded(this.newParent);
        this.controller.MoveTo(this.node, this.newParent, this.newIndex);
        this.controller.RemoveUncategorizedIfEmpty(this.oldParent);
        this.controller.ScheduleSave();
    }
}
