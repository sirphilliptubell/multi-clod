# src/MultiClod.App/Undo/RenameTreeEdit.cs

- RenameTreeEdit · class · L6-L32 — public sealed class RenameTreeEdit : IReversibleTreeEdit
- RenameTreeEdit · method · L13-L19 — private RenameTreeEdit(SessionTreeController controller, TreeNodeViewModel node, string oldName, string newName)
- Apply · method · L22-L27 — public static RenameTreeEdit Apply(SessionTreeController controller, TreeNodeViewModel node, string newName)
- Undo · method · L29-L29 — public void Undo() => this.controller.Rename(this.node, this.oldName);
- Redo · method · L31-L31 — public void Redo() => this.controller.Rename(this.node, this.newName);
