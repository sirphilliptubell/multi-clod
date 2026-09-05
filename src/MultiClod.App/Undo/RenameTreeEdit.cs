namespace MultiClod.App.Undo;

/// <summary>
/// Renames a node and captures its old name to put back on undo.
/// </summary>
public sealed class RenameTreeEdit : IReversibleTreeEdit
{
    private readonly SessionTreeController controller;
    private readonly TreeNodeViewModel node;
    private readonly string oldName;
    private readonly string newName;

    private RenameTreeEdit(SessionTreeController controller, TreeNodeViewModel node, string oldName, string newName)
    {
        this.controller = controller;
        this.node = node;
        this.oldName = oldName;
        this.newName = newName;
    }

    /// <summary>Captures node's current name, then renames it.</summary>
    public static RenameTreeEdit Apply(SessionTreeController controller, TreeNodeViewModel node, string newName)
    {
        var oldName = node.Name;
        controller.Rename(node, newName);
        return new RenameTreeEdit(controller, node, oldName, newName);
    }

    public void Undo() => this.controller.Rename(this.node, this.oldName);

    public void Redo() => this.controller.Rename(this.node, this.newName);
}
