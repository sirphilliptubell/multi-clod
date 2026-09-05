using MultiClod.App.Persistence;
using MultiClod.App.Undo;

namespace MultiClod.App.Tests;

public sealed class RenameTreeEditTests
{
    [Test]
    public async Task Undo_RestoresOriginalName()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var controller = new SessionTreeController(new SessionStore(scratchDir));
            var project = controller.AddProject("A");

            var edit = RenameTreeEdit.Apply(controller, project, "B");
            await Assert.That(project.Name).IsEqualTo("B");

            edit.Undo();

            await Assert.That(project.Name).IsEqualTo("A");
        }
        finally
        {
            DeleteScratchDirectory(scratchDir);
        }
    }

    [Test]
    public async Task Undo_ThenRedo_RenamesAgain()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var controller = new SessionTreeController(new SessionStore(scratchDir));
            var project = controller.AddProject("A");

            var edit = RenameTreeEdit.Apply(controller, project, "B");
            edit.Undo();
            edit.Redo();

            await Assert.That(project.Name).IsEqualTo("B");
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
