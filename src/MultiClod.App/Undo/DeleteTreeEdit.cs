using System;

namespace MultiClod.App.Undo;

/// <summary>
/// Removes a node and captures enough state (old parent, old sibling index) to put it back exactly
/// where it was, including resurrecting Uncategorized if the delete emptied it - see
/// SessionTreeController.EnsureUncategorizedPresentIfNeeded. Session-specific side effects (closing
/// tabs, stopping processes, cost-monitor registration) aren't tree bookkeeping, so the caller
/// supplies them as hooks run around each removal/restore rather than this type knowing about them.
/// </summary>
public sealed class DeleteTreeEdit : IReversibleTreeEdit
{
    private readonly SessionTreeController controller;
    private readonly TreeNodeViewModel node;
    private readonly TreeNodeViewModel? oldParent;
    private readonly int oldIndex;
    private readonly Action<TreeNodeViewModel> beforeRemove;
    private readonly Action<TreeNodeViewModel> afterRemove;
    private readonly Action<TreeNodeViewModel> afterRestore;

    private DeleteTreeEdit(
        SessionTreeController controller,
        TreeNodeViewModel node,
        TreeNodeViewModel? oldParent,
        int oldIndex,
        Action<TreeNodeViewModel> beforeRemove,
        Action<TreeNodeViewModel> afterRemove,
        Action<TreeNodeViewModel> afterRestore)
    {
        this.controller = controller;
        this.node = node;
        this.oldParent = oldParent;
        this.oldIndex = oldIndex;
        this.beforeRemove = beforeRemove;
        this.afterRemove = afterRemove;
        this.afterRestore = afterRestore;
    }

    /// <summary>
    /// Captures node's current position, runs <paramref name="beforeRemove"/>, then deletes it and
    /// runs <paramref name="afterRemove"/>. Returns null - without capturing or running anything
    /// destructive beyond <paramref name="beforeRemove"/> - if the controller refuses the delete
    /// (e.g. node still has children), so the caller can surface the same error it always has.
    /// </summary>
    public static DeleteTreeEdit? TryApply(
        SessionTreeController controller,
        TreeNodeViewModel node,
        Action<TreeNodeViewModel> beforeRemove,
        Action<TreeNodeViewModel> afterRemove,
        Action<TreeNodeViewModel> afterRestore,
        out string? error)
    {
        var oldParent = node.Parent;
        var oldSiblings = oldParent?.Children ?? controller.RootNodes;
        var oldIndex = oldSiblings.IndexOf(node);

        beforeRemove(node);

        if (!controller.TryDelete(node, out error))
        {
            return null;
        }

        afterRemove(node);

        return new DeleteTreeEdit(controller, node, oldParent, oldIndex, beforeRemove, afterRemove, afterRestore);
    }

    public void Undo()
    {
        this.controller.EnsureUncategorizedPresentIfNeeded(this.oldParent);
        this.controller.EnsureArchivePresentIfNeeded(this.oldParent);

        var siblings = this.oldParent?.Children ?? this.controller.RootNodes;
        siblings.Insert(Math.Clamp(this.oldIndex, 0, siblings.Count), this.node);
        this.node.Parent = this.oldParent;

        this.afterRestore(this.node);
        this.controller.ScheduleSave();
    }

    public void Redo()
    {
        this.beforeRemove(this.node);
        this.controller.TryDelete(this.node, out _);
        this.afterRemove(this.node);
    }
}
