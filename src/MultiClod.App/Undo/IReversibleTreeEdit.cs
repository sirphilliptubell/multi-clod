namespace MultiClod.App.Undo;

/// <summary>
/// A tree mutation (move, delete) that knows how to reverse and replay itself. UndoManager only
/// stacks and replays these - see MoveTreeEdit/DeleteTreeEdit for what a "move" or "delete" is and
/// for the Uncategorized-folder bookkeeping both share.
/// </summary>
public interface IReversibleTreeEdit
{
    void Undo();

    void Redo();
}
