using MultiClod.App.Persistence;
using MultiClod.App.Undo;

namespace MultiClod.App.Tests;

public sealed class MoveTreeEditTests
{
    [Test]
    public async Task Undo_RestoresOriginalParentAndIndex()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var controller = new SessionTreeController(new SessionStore(scratchDir));
            var projectA = controller.AddProject("A");
            var projectB = controller.AddProject("B");
            var session = controller.AddSession(projectA, "session", @"C:\work");

            var edit = MoveTreeEdit.Apply(controller, session, projectB, 0);
            await Assert.That(session.Parent).IsEqualTo(projectB);

            edit.Undo();

            await Assert.That(session.Parent).IsEqualTo(projectA);
            await Assert.That(projectA.Children).Contains(session);
            await Assert.That(projectB.Children).DoesNotContain(session);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task Undo_ThenRedo_MovesBackToNewParent()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var controller = new SessionTreeController(new SessionStore(scratchDir));
            var projectA = controller.AddProject("A");
            var projectB = controller.AddProject("B");
            var session = controller.AddSession(projectA, "session", @"C:\work");

            var edit = MoveTreeEdit.Apply(controller, session, projectB, 0);
            edit.Undo();
            edit.Redo();

            await Assert.That(session.Parent).IsEqualTo(projectB);
            await Assert.That(projectB.Children).Contains(session);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task Undo_RestoringLastChildOutOfUncategorized_ResurrectsUncategorized()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var controller = new SessionTreeController(new SessionStore(scratchDir));
            var uncategorized = controller.GetOrCreateUncategorized();
            var session = controller.AddSession(uncategorized, "session", @"C:\work");
            var projectB = controller.AddProject("B");

            // Moving session out of Uncategorized empties and auto-removes the pseudo-project.
            var edit = MoveTreeEdit.Apply(controller, session, projectB, 0);
            await Assert.That(controller.RootNodes).DoesNotContain(uncategorized);

            edit.Undo();

            await Assert.That(controller.RootNodes).Contains(uncategorized);
            await Assert.That(uncategorized.Children).Contains(session);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    private static string CreateScratchDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(path);
        return path;
    }

    private static void DeleteScratchDirectory(string path)
    {
        try
        {
            Directory.Delete(path, recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }
}
