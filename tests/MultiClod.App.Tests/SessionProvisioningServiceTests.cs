using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using MultiClod.App.Provisioning;
using MultiClod.Git;
using MultiClod.Git.Commands;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class SessionProvisioningServiceTests : IDisposable
{
    private readonly Mock<IGitWorktreeAdd> worktreeAdd = new();
    private readonly Mock<IGitSubmoduleUpdate> submoduleUpdate = new();
    private readonly string scratch = Path.Combine(Path.GetTempPath(), "multi-clod-prov-" + Guid.NewGuid().ToString("N"));

    public SessionProvisioningServiceTests()
    {
        Directory.CreateDirectory(this.scratch);
    }

    public void Dispose()
    {
        Directory.Delete(this.scratch, recursive: true);
    }

    private string LogPath => Path.Combine(this.scratch, "log.txt");

    private SessionProvisioningService Create() => new(this.worktreeAdd.Object, this.submoduleUpdate.Object);

    // Completed fires on a thread-pool thread here (no WPF context in tests), so wait on a TCS.
    private static Task<ProvisioningOutcome> NextOutcome(SessionProvisioningService service)
    {
        var tcs = new TaskCompletionSource<ProvisioningOutcome>(TaskCreationOptions.RunContinuationsAsynchronously);
        service.Completed += (_, outcome) => tcs.TrySetResult(outcome);
        return tcs.Task;
    }

    private void WorktreeAddEmits(params string[] lines)
    {
        this.worktreeAdd
            .Setup(c => c.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Action<GitWorktreeAddOptions>?>(), It.IsAny<CancellationToken>()))
            .Returns((string _, string _, Action<GitWorktreeAddOptions>? configure, CancellationToken _) =>
            {
                var options = new GitWorktreeAddOptions();
                configure?.Invoke(options);
                foreach (var line in lines)
                {
                    options.OnOutputLine?.Invoke(line);
                }

                return Task.CompletedTask;
            });
    }

    private static GitCommandFailedException Failed(string stderr = "fatal") => new(["x"], new CliResult(128, string.Empty, stderr));

    [Test]
    public async Task Start_WorktreeAddSucceeds_StreamsLinesToLogAndCompletesSucceeded()
    {
        this.WorktreeAddEmits("Preparing worktree (new branch 'fix')", "HEAD is now at abc init");
        using var service = this.Create();
        var outcome = NextOutcome(service);

        service.Start(Guid.NewGuid(), "C:\\repo", "fix", "origin/main", "C:\\repo.worktrees\\fix", checkoutSubmodules: false, recursive: false, this.LogPath);

        await Assert.That(await outcome).IsEqualTo(ProvisioningOutcome.Succeeded);
        await Assert.That(await File.ReadAllTextAsync(this.LogPath)).IsEqualTo("Preparing worktree (new branch 'fix')\r\nHEAD is now at abc init\r\n");
    }

    [Test]
    public async Task Start_AddsNewBranchOffBaseAtTheGivenPath()
    {
        GitWorktreeAddOptions? captured = null;
        string? path = null;
        this.worktreeAdd
            .Setup(c => c.AddAsync("C:\\repo", It.IsAny<string>(), It.IsAny<Action<GitWorktreeAddOptions>?>(), It.IsAny<CancellationToken>()))
            .Callback((string _, string p, Action<GitWorktreeAddOptions>? configure, CancellationToken _) =>
            {
                path = p;
                captured = new GitWorktreeAddOptions();
                configure?.Invoke(captured);
            })
            .Returns(Task.CompletedTask);
        using var service = this.Create();
        var outcome = NextOutcome(service);

        service.Start(Guid.NewGuid(), "C:\\repo", "fix", "origin/main", "C:\\repo.worktrees\\fix", false, false, this.LogPath);
        await outcome;

        await Assert.That(path).IsEqualTo("C:\\repo.worktrees\\fix");
        await Assert.That(captured!.NewBranch).IsEqualTo("fix");
        await Assert.That(captured.CommitIsh).IsEqualTo("origin/main");
    }

    [Test]
    public async Task StartFromRef_ExistingLocalBranch_ChecksItOutWithoutNewBranch()
    {
        GitWorktreeAddOptions? captured = null;
        this.worktreeAdd
            .Setup(c => c.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Action<GitWorktreeAddOptions>?>(), It.IsAny<CancellationToken>()))
            .Callback((string _, string _, Action<GitWorktreeAddOptions>? configure, CancellationToken _) =>
            {
                captured = new GitWorktreeAddOptions();
                configure?.Invoke(captured);
            })
            .Returns(Task.CompletedTask);
        using var service = this.Create();
        var outcome = NextOutcome(service);

        service.StartFromRef(Guid.NewGuid(), "C:\\repo", "feature", toBranchExistsLocally: true, "ignored", "C:\\wt\\feature", false, false, this.LogPath);
        await outcome;

        await Assert.That(captured!.NewBranch).IsNull();
        await Assert.That(captured.CommitIsh).IsEqualTo("feature");
    }

    [Test]
    public async Task StartFromRef_NewBranch_CreatesItOffFromBranch()
    {
        GitWorktreeAddOptions? captured = null;
        this.worktreeAdd
            .Setup(c => c.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Action<GitWorktreeAddOptions>?>(), It.IsAny<CancellationToken>()))
            .Callback((string _, string _, Action<GitWorktreeAddOptions>? configure, CancellationToken _) =>
            {
                captured = new GitWorktreeAddOptions();
                configure?.Invoke(captured);
            })
            .Returns(Task.CompletedTask);
        using var service = this.Create();
        var outcome = NextOutcome(service);

        service.StartFromRef(Guid.NewGuid(), "C:\\repo", "feature", toBranchExistsLocally: false, "origin/main", "C:\\wt\\feature", false, false, this.LogPath);
        await outcome;

        await Assert.That(captured!.NewBranch).IsEqualTo("feature");
        await Assert.That(captured.CommitIsh).IsEqualTo("origin/main");
    }

    [Test]
    public async Task Start_WorktreeAddFails_CompletesWorktreeAddFailedAndSkipsSubmodules()
    {
        this.worktreeAdd
            .Setup(c => c.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Action<GitWorktreeAddOptions>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(Failed());
        using var service = this.Create();
        var outcome = NextOutcome(service);

        service.Start(Guid.NewGuid(), "C:\\repo", "fix", "origin/main", "C:\\wt\\fix", checkoutSubmodules: true, recursive: true, this.LogPath);

        await Assert.That(await outcome).IsEqualTo(ProvisioningOutcome.WorktreeAddFailed);
        this.submoduleUpdate.VerifyNoOtherCalls();
    }

    [Test]
    public async Task Start_GitMissing_WritesTheNotFoundLineToTheLog()
    {
        this.worktreeAdd
            .Setup(c => c.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Action<GitWorktreeAddOptions>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new GitNotFoundException(new InvalidOperationException()));
        using var service = this.Create();
        var outcome = NextOutcome(service);

        service.Start(Guid.NewGuid(), "C:\\repo", "fix", "origin/main", "C:\\wt\\fix", false, false, this.LogPath);

        await Assert.That(await outcome).IsEqualTo(ProvisioningOutcome.WorktreeAddFailed);
        await Assert.That(await File.ReadAllTextAsync(this.LogPath)).Contains("git was not found on PATH.");
    }

    [Test]
    public async Task Start_SubmoduleStepFails_CompletesSubmoduleCheckoutFailed()
    {
        this.WorktreeAddEmits("added");
        this.submoduleUpdate
            .Setup(c => c.UpdateAsync("C:\\wt\\fix", It.IsAny<Action<GitSubmoduleUpdateOptions>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(Failed());
        using var service = this.Create();
        var outcome = NextOutcome(service);

        service.Start(Guid.NewGuid(), "C:\\repo", "fix", "origin/main", "C:\\wt\\fix", checkoutSubmodules: true, recursive: false, this.LogPath);

        await Assert.That(await outcome).IsEqualTo(ProvisioningOutcome.SubmoduleCheckoutFailed);
    }

    [Test]
    public async Task Start_SubmoduleStep_StartsItsOwnFreshLog()
    {
        this.WorktreeAddEmits("worktree line");
        this.submoduleUpdate
            .Setup(c => c.UpdateAsync("C:\\wt\\fix", It.IsAny<Action<GitSubmoduleUpdateOptions>?>(), It.IsAny<CancellationToken>()))
            .Returns((string _, Action<GitSubmoduleUpdateOptions>? configure, CancellationToken _) =>
            {
                var options = new GitSubmoduleUpdateOptions();
                configure?.Invoke(options);
                options.OnOutputLine?.Invoke("submodule line");
                return Task.CompletedTask;
            });
        using var service = this.Create();
        var outcome = NextOutcome(service);

        service.Start(Guid.NewGuid(), "C:\\repo", "fix", "origin/main", "C:\\wt\\fix", true, true, this.LogPath);

        await Assert.That(await outcome).IsEqualTo(ProvisioningOutcome.Succeeded);

        // The log file is created fresh per step (as before), so only the last step's output remains.
        await Assert.That(await File.ReadAllTextAsync(this.LogPath)).IsEqualTo("submodule line\r\n");
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task StartSubmoduleOnlyRetry_PassesRecursiveAndReportsOutcome(bool recursive)
    {
        GitSubmoduleUpdateOptions? captured = null;
        this.submoduleUpdate
            .Setup(c => c.UpdateAsync("C:\\wt\\fix", It.IsAny<Action<GitSubmoduleUpdateOptions>?>(), It.IsAny<CancellationToken>()))
            .Callback((string _, Action<GitSubmoduleUpdateOptions>? configure, CancellationToken _) =>
            {
                captured = new GitSubmoduleUpdateOptions();
                configure?.Invoke(captured);
            })
            .Returns(Task.CompletedTask);
        using var service = this.Create();
        var outcome = NextOutcome(service);

        service.StartSubmoduleOnlyRetry(Guid.NewGuid(), "C:\\wt\\fix", recursive, this.LogPath);

        await Assert.That(await outcome).IsEqualTo(ProvisioningOutcome.Succeeded);
        await Assert.That(captured!.Recursive).IsEqualTo(recursive);
        this.worktreeAdd.VerifyNoOtherCalls();
    }

    [Test]
    public async Task Cancel_RunningJob_DoesNotRaiseCompleted()
    {
        var started = new TaskCompletionSource();
        this.worktreeAdd
            .Setup(c => c.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Action<GitWorktreeAddOptions>?>(), It.IsAny<CancellationToken>()))
            .Returns(async (string _, string _, Action<GitWorktreeAddOptions>? _, CancellationToken token) =>
            {
                started.SetResult();
                await Task.Delay(Timeout.Infinite, token);
            });
        using var service = this.Create();
        var completed = false;
        service.Completed += (_, _) => completed = true;
        var sessionId = Guid.NewGuid();

        service.Start(sessionId, "C:\\repo", "fix", "origin/main", "C:\\wt\\fix", false, false, this.LogPath);
        await started.Task;
        service.Cancel(sessionId);
        await Task.Delay(200);

        await Assert.That(completed).IsFalse();
        await Assert.That(service.IsProvisioning(sessionId)).IsFalse();
    }
}
