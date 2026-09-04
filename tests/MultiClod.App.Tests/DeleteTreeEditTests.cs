using MultiClod.App.Persistence;
using MultiClod.App.Undo;

namespace MultiClod.App.Tests;

public sealed class DeleteTreeEditTests
{
    [Test]
    public async Task TryApply_RunsHooksAndRemovesNode()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var controller = new SessionTreeController(new SessionStore(scratchDir));
            var project = controller.AddProject("A");
            var session = controller.AddSession(project, "session", @"C:\work");

            var removed = new List<TreeNodeViewModel>();

            var edit = DeleteTreeEdit.TryApply(
                controller,
                session,
                beforeRemove: n => removed.Add(n),
                afterRemove: _ => { },
                afterRestore: _ => { },
                out var error);

            await Assert.That(edit).IsNotNull();
            await Assert.That(error).IsNull();
            await Assert.That(project.Children).DoesNotContain(session);
            await Assert.That(removed).Contains(session);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task TryApply_NodeStillHasChildren_ReturnsNullAndSurfacesError()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var controller = new SessionTreeController(new SessionStore(scratchDir));
            var project = controller.AddProject("A");
            controller.AddSession(project, "session", @"C:\work");

            var edit = DeleteTreeEdit.TryApply(
                controller,
                project,
                beforeRemove: _ => { },
                afterRemove: _ => { },
                afterRestore: _ => { },
                out var error);

            await Assert.That(edit).IsNull();
            await Assert.That(error).IsNotNull();
            await Assert.That(controller.RootNodes).Contains(project);
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task Undo_RestoresNodeAtOriginalIndex()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var controller = new SessionTreeController(new SessionStore(scratchDir));
            var project = controller.AddProject("A");
            var first = controller.AddSession(project, "first", @"C:\work");
            var second = controller.AddSession(project, "second", @"C:\work");

            var edit = DeleteTreeEdit.TryApply(
                controller,
                first,
                beforeRemove: _ => { },
                afterRemove: _ => { },
                afterRestore: _ => { },
                out _)!;

            edit.Undo();

            await Assert.That(project.Children.IndexOf(first)).IsEqualTo(0);
            await Assert.That(project.Children.IndexOf(second)).IsEqualTo(1);
            await Assert.That(first.Parent).IsEqualTo(project);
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

            var edit = DeleteTreeEdit.TryApply(
                controller,
                session,
                beforeRemove: _ => { },
                afterRemove: _ => { },
                afterRestore: _ => { },
                out _)!;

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

    [Test]
    public async Task Redo_RunsHooksAndDeletesAgain()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var controller = new SessionTreeController(new SessionStore(scratchDir));
            var project = controller.AddProject("A");
            var session = controller.AddSession(project, "session", @"C:\work");

            var removeCount = 0;

            var edit = DeleteTreeEdit.TryApply(
                controller,
                session,
                beforeRemove: _ => removeCount++,
                afterRemove: _ => { },
                afterRestore: _ => { },
                out _)!;

            edit.Undo();
            edit.Redo();

            await Assert.That(removeCount).IsEqualTo(2);
            await Assert.That(project.Children).DoesNotContain(session);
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
