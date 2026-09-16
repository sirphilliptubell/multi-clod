using MultiClod.App.Persistence;
using MultiClod.App.Provisioning;
using MultiClod.App.Validation;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class SessionTreeControllerProvisioningTests
{
    [Test]
    public async Task AddProvisioningSession_AddsInProgressNodeToTree()
    {
        var controller = new SessionTreeController(new SessionStore(CreateScratchDirectory()));
        var project = controller.AddProject("proj");

        var session = controller.AddProvisioningSession(project, "test", @"C:\does-not-exist-yet", "log.txt", checkoutRecursive: true);

        await Assert.That(session.IsProvisioning).IsTrue();
        await Assert.That(session.ProvisioningLogPath).IsEqualTo("log.txt");
        await Assert.That(session.ProvisioningCheckoutRecursive).IsTrue();
        await Assert.That(project.Children).Contains(session);
    }

    [Test]
    public async Task MarkProvisioningSucceeded_ClearsStateAndLogPath_AndSetsDoneActivity()
    {
        var controller = new SessionTreeController(new SessionStore(CreateScratchDirectory()));
        var project = controller.AddProject("proj");
        var session = controller.AddProvisioningSession(project, "test", Path.GetTempPath(), "log.txt", checkoutRecursive: false);

        controller.MarkProvisioningSucceeded(session);

        await Assert.That(session.IsProvisioning).IsFalse();
        await Assert.That(session.ProvisioningLogPath).IsNull();
        await Assert.That(session.Activity).IsEqualTo(SessionActivity.Done);
        await Assert.That(session.ValidationProblem).IsEqualTo(SessionValidationProblem.None);
    }

    [Test]
    public async Task MarkProvisioningFailed_WorktreeCreated_BecomesNonBlockingWarning()
    {
        var controller = new SessionTreeController(new SessionStore(CreateScratchDirectory()));
        var project = controller.AddProject("proj");

        // A real, existing directory - stands in for "worktree add succeeded".
        var session = controller.AddProvisioningSession(project, "test", Path.GetTempPath(), "log.txt", checkoutRecursive: false);

        controller.MarkProvisioningFailed(session, worktreeCreated: true);

        await Assert.That(session.HasProvisioningWarning).IsTrue();
        await Assert.That(session.ProvisioningLogPath).IsEqualTo("log.txt");
        await Assert.That(session.Activity).IsEqualTo(SessionActivity.Error);

        // Non-blocking: the directory genuinely exists, so ordinary validation still passes.
        await Assert.That(session.ValidationProblem).IsEqualTo(SessionValidationProblem.None);
    }

    [Test]
    public async Task MarkProvisioningFailed_WorktreeNotCreated_FallsThroughToWorkingDirectoryMissing()
    {
        var controller = new SessionTreeController(new SessionStore(CreateScratchDirectory()));
        var project = controller.AddProject("proj");
        var missingPath = Path.Combine(Path.GetTempPath(), "MultiClod.App.Tests", "does-not-exist", Guid.NewGuid().ToString());
        var session = controller.AddProvisioningSession(project, "test", missingPath, "log.txt", checkoutRecursive: false);

        controller.MarkProvisioningFailed(session, worktreeCreated: false);

        await Assert.That(session.IsProvisioning).IsFalse();
        await Assert.That(session.HasProvisioningWarning).IsFalse();
        await Assert.That(session.ProvisioningLogPath).IsEqualTo("log.txt");
        await Assert.That(session.ValidationProblem).IsEqualTo(SessionValidationProblem.WorkingDirectoryMissing);
    }

    [Test]
    public async Task Load_SessionStillInProgress_NormalizesBasedOnWhetherDirectoryExists()
    {
        var scratchDir = CreateScratchDirectory();
        try
        {
            var existingDir = Path.Combine(scratchDir, "existing-worktree");
            Directory.CreateDirectory(existingDir);
            var missingDir = Path.Combine(scratchDir, "missing-worktree");

            var existingId = Guid.NewGuid();
            var missingId = Guid.NewGuid();
            var file = new SessionsFile
            {
                Sessions =
                [
                    new SessionRecord
                    {
                        Id = existingId,
                        ClaudeSessionId = Guid.NewGuid(),
                        Name = "existing",
                        WorkingDirectory = existingDir,
                        ProvisioningState = SessionProvisioningState.InProgress,
                        ProvisioningLogPath = "log.txt",
                    },
                    new SessionRecord
                    {
                        Id = missingId,
                        ClaudeSessionId = Guid.NewGuid(),
                        Name = "missing",
                        WorkingDirectory = missingDir,
                        ProvisioningState = SessionProvisioningState.InProgress,
                        ProvisioningLogPath = "log.txt",
                    },
                ],
                Hierarchy =
                [
                    new SessionHierarchyNode { SessionId = existingId },
                    new SessionHierarchyNode { SessionId = missingId },
                ],
            };

            var store = new SessionStore(scratchDir);
            store.ScheduleSave(file);
            store.Flush();

            var controller = new SessionTreeController(new SessionStore(scratchDir));
            controller.Load();

            var existingNode = controller.AllSessionNodes().Single(s => s.Id == existingId);
            var missingNode = controller.AllSessionNodes().Single(s => s.Id == missingId);

            await Assert.That(existingNode.HasProvisioningWarning).IsTrue();
            await Assert.That(existingNode.ValidationProblem).IsEqualTo(SessionValidationProblem.None);

            await Assert.That(missingNode.IsProvisioning).IsFalse();
            await Assert.That(missingNode.HasProvisioningWarning).IsFalse();
            await Assert.That(missingNode.ValidationProblem).IsEqualTo(SessionValidationProblem.WorkingDirectoryMissing);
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
        catch (IOException)
        {
        }
    }
}
