using MultiClod.App.SessionScope;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class SessionPanelAvailabilityComputeTests
{
    [Test]
    public async Task ComputeAsync_InsideRepoWithClaudeMd_ReportsContextAndRepoRoot()
    {
        var scratchDir = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(scratchDir);
        try
        {
            File.WriteAllText(Path.Combine(scratchDir, "CLAUDE.md"), "# notes");
            var repository = new FakeRepositoryInspector { RepoFolders = { scratchDir } };

            var availability = await SessionPanelAvailability.ComputeAsync(repository, scratchDir);

            await Assert.That(availability.RepoRoot).IsEqualTo(scratchDir);
            await Assert.That(availability.HasContextSkills).IsTrue();
            await Assert.That(availability.HasOutputStyles).IsFalse();
        }
        finally
        {
            Directory.Delete(scratchDir, recursive: true);
        }
    }

    [Test]
    public async Task ComputeAsync_NotARepo_HasNoRepoRootAndNoRepoScopedContent()
    {
        var repository = new FakeRepositoryInspector();

        var availability = await SessionPanelAvailability.ComputeAsync(repository, Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", Guid.NewGuid().ToString()));

        await Assert.That(availability.RepoRoot).IsNull();
        await Assert.That(availability.HasContextSkills).IsFalse();
        await Assert.That(availability.HasOutputStyles).IsFalse();
    }
}
