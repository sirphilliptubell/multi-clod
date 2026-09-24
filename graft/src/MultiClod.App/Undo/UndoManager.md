# src/MultiClod.App/Undo/UndoManager.cs

- UndoManager · class · L8-L54 — public sealed class UndoManager
- Push · method · L15-L24 — public void Push(IReversibleTreeEdit edit)
- TryUndo · method · L26-L38 — public bool TryUndo()
- TryRedo · method · L40-L51 — public bool TryRedo()
- UndoEntry · class · L53-L53 — private readonly record struct UndoEntry(Action Undo, Action Redo);
