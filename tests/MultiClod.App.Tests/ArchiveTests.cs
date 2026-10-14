using MultiClod.App.Persistence;
using MultiClod.App.Undo;

namespace MultiClod.App.Tests;

public sealed class ArchiveTests
{
    [Test]
    public async Task ArchiveSession_CreatesCollapsedArchiveLastUnderProject()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var controller = new SessionTreeController(new SessionStore(scratchDir));
            var project = controller.AddProject("P");
            var session = controller.AddSession(project, "s", @"C:\work");

            controller.ArchiveSession(session, project);
            var added = controller.AddSession(project, "later", @"C:\work");

            var archive = project.Children.OfType<ArchiveNodeViewModel>().Single();
            await Assert.That(archive.IsExpanded).IsFalse();
            await Assert.That(project.Children.Last()).IsEqualTo(archive);
            await Assert.That(project.Children.IndexOf(added)).IsLessThan(project.Children.IndexOf(archive));
            await Assert.That(archive.Children).Contains(session);
            await Assert.That(SessionTreeController.FindArchiveProject(session)).IsNull();
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task Archive_RoundTripsThroughStore_AndLoadsCollapsed()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var store = new SessionStore(scratchDir);
            var controller = new SessionTreeController(store);
            var project = controller.AddProject("P");
            var session = controller.AddSession(project, "s", @"C:\work");
            controller.ArchiveSession(session, project);
            controller.Flush();

            var reloaded = new SessionTreeController(new SessionStore(scratchDir));
            reloaded.Load();

            var reloadedProject = reloaded.RootNodes.OfType<ProjectNodeViewModel>().Single();
            var archive = reloadedProject.Children.OfType<ArchiveNodeViewModel>().Single();
            await Assert.That(archive.IsExpanded).IsFalse();
            await Assert.That(archive.Children.Single().Name).IsEqualTo("s");
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task Archive_DisappearsWhenEmptied_AndReturnsOnUndo()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var controller = new SessionTreeController(new SessionStore(scratchDir));
            var project = controller.AddProject("P");
            var other = controller.AddProject("Q");
            var session = controller.AddSession(project, "s", @"C:\work");
            controller.ArchiveSession(session, project);

            var restore = MoveTreeEdit.Apply(controller, session, other, 0);
            await Assert.That(project.Children.OfType<ArchiveNodeViewModel>().Any()).IsFalse();

            restore.Undo();
            await Assert.That(project.Children.OfType<ArchiveNodeViewModel>().Single().Children).Contains(session);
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
