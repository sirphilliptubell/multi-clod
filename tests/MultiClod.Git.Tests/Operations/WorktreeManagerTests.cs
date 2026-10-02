using Moq;
using MultiClod.Git;
using MultiClod.Git.Commands;
using MultiClod.Git.Operations;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.Git.Tests.Operations;

public sealed class WorktreeManagerTests : IDisposable
{
    private readonly Mock<IGitWorktreeAdd> worktreeAdd = new();
    private readonly Mock<IGitWorktreeRemove> worktreeRemove = new();
    private readonly Mock<IGitSubmoduleUpdate> submoduleUpdate = new();
    private readonly string temp = Path.Combine(Path.GetTempPath(), "multi-clod-wtm-" + Guid.NewGuid().ToString("N"));

    public WorktreeManagerTests()
    {
        Directory.CreateDirectory(this.temp);
    }

    public void Dispose()
    {
        Directory.Delete(this.temp, recursive: true);
    }

    private WorktreeManager Create() => new(this.worktreeAdd.Object, this.worktreeRemove.Object, this.submoduleUpdate.Object);

    private static GitCommandFailedException Failed(string stderr) =>
        new(["x"], new CliResult(128, string.Empty, stderr));

    // --- ComputeWorktreePath

    [Test]
    public async Task ComputeWorktreePath_NoCentralRoot_UsesSiblingWorktreesFolder()
    {
        var path = this.Create().ComputeWorktreePath("C:\\git\\multi-clod", "fix-login", "multi-clod", null);

        await Assert.That(path).IsEqualTo("C:\\git\\multi-clod.worktrees\\fix-login");
    }

    [Test]
    public async Task ComputeWorktreePath_TrailingSeparatorOnRepoRoot_IsIgnored()
    {
        var path = this.Create().ComputeWorktreePath("C:\\git\\multi-clod\\", "fix-login", "multi-clod", "");

        await Assert.That(path).IsEqualTo("C:\\git\\multi-clod.worktrees\\fix-login");
    }

    [Test]
    public async Task ComputeWorktreePath_CentralRoot_PrefixesRepositoryName()
    {
        var path = this.Create().ComputeWorktreePath("C:\\git\\multi-clod", "fix-login", "multi-clod", "C:\\wt");

        await Assert.That(path).IsEqualTo("C:\\wt\\multi-clod.fix-login");
    }

    // --- CreateAsync

    [Test]
    public async Task Create_Success_AddsNewBranchOffBaseAtComputedPath_AndCreatesParentFolder()
    {
        var repoRoot = Path.Combine(this.temp, "repo");
        string? addedPath = null;
        GitWorktreeAddOptions? options = null;
        this.worktreeAdd
            .Setup(c => c.AddAsync(repoRoot, It.IsAny<string>(), It.IsAny<Action<GitWorktreeAddOptions>?>(), It.IsAny<CancellationToken>()))
            .Callback((string _, string path, Action<GitWorktreeAddOptions>? configure, CancellationToken _) =>
            {
                addedPath = path;
                options = new GitWorktreeAddOptions();
                configure?.Invoke(options);
            })
            .Returns(Task.CompletedTask);
        var lines = new List<string>();

        var result = await this.Create().CreateAsync(repoRoot, "fix", "origin/main", "repo", null, lines.Add, CancellationToken.None);

        var expectedPath = Path.Combine(repoRoot + ".worktrees", "fix");
        await Assert.That(result.Success).IsTrue();
        await Assert.That(result.WorktreePath).IsEqualTo(expectedPath);
        await Assert.That(result.Error).IsEqualTo(string.Empty);
        await Assert.That(addedPath).IsEqualTo(expectedPath);
        await Assert.That(options!.NewBranch).IsEqualTo("fix");
        await Assert.That(options.CommitIsh).IsEqualTo("origin/main");
        await Assert.That(options.OnOutputLine).IsNotNull();
        await Assert.That(Directory.Exists(repoRoot + ".worktrees")).IsTrue();
    }

    [Test]
    public async Task Create_BranchAlreadyExists_ReturnsGitsMessageVerbatimAndNoPath()
    {
        this.worktreeAdd
            .Setup(c => c.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Action<GitWorktreeAddOptions>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(Failed("  fatal: a branch named 'fix' already exists\n"));

        var result = await this.Create().CreateAsync(Path.Combine(this.temp, "repo"), "fix", "origin/main", "repo", null, null, CancellationToken.None);

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.WorktreePath).IsEqualTo(string.Empty);
        await Assert.That(result.Error).IsEqualTo("fatal: a branch named 'fix' already exists");
    }

    [Test]
    public async Task Create_GitPrintedNothing_UsesGenericMessage()
    {
        this.worktreeAdd
            .Setup(c => c.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Action<GitWorktreeAddOptions>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(Failed("   "));

        var result = await this.Create().CreateAsync(Path.Combine(this.temp, "repo"), "fix", "origin/main", "repo", null, null, CancellationToken.None);

        await Assert.That(result.Error).IsEqualTo("git worktree add failed.");
    }

    [Test]
    public async Task Create_GitMissing_ReturnsFailureNotAnException()
    {
        this.worktreeAdd
            .Setup(c => c.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Action<GitWorktreeAddOptions>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new GitNotFoundException(new InvalidOperationException()));

        var result = await this.Create().CreateAsync(Path.Combine(this.temp, "repo"), "fix", "origin/main", "repo", null, null, CancellationToken.None);

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Error).IsNotEmpty();
    }

    [Test]
    public async Task Create_ParentFolderCannotBeCreated_NamesTheFolderAndNeverRunsGit()
    {
        // A file where a directory is needed makes CreateDirectory fail.
        var blocker = Path.Combine(this.temp, "blocker");
        await File.WriteAllTextAsync(blocker, "x");
        var centralRoot = Path.Combine(blocker, "sub");

        var result = await this.Create().CreateAsync(Path.Combine(this.temp, "repo"), "fix", "origin/main", "repo", centralRoot, null, CancellationToken.None);

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.WorktreePath).IsEqualTo(string.Empty);
        await Assert.That(result.Error).Contains($"Could not create '{centralRoot}'");
        this.worktreeAdd.VerifyNoOtherCalls();
    }

    [Test]
    public async Task Create_Cancellation_Propagates()
    {
        this.worktreeAdd
            .Setup(c => c.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Action<GitWorktreeAddOptions>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException());

        await Assert.That(async () => await this.Create().CreateAsync(Path.Combine(this.temp, "repo"), "fix", "origin/main", "repo", null, null, CancellationToken.None))
            .Throws<OperationCanceledException>();
    }

    // --- RemoveAsync

    [Test]
    public async Task Remove_IsAlwaysForced()
    {
        GitWorktreeRemoveOptions? options = null;
        this.worktreeRemove
            .Setup(c => c.RemoveAsync("C:\\repo", "C:\\wt\\x", It.IsAny<Action<GitWorktreeRemoveOptions>?>(), It.IsAny<CancellationToken>()))
            .Callback((string _, string _, Action<GitWorktreeRemoveOptions>? configure, CancellationToken _) =>
            {
                options = new GitWorktreeRemoveOptions();
                configure?.Invoke(options);
            })
            .Returns(Task.CompletedTask);

        var result = await this.Create().RemoveAsync("C:\\repo", "C:\\wt\\x", CancellationToken.None);

        await Assert.That(result.Success).IsTrue();
        await Assert.That(options!.Force).IsTrue();
    }

    [Test]
    public async Task Remove_Failure_CarriesGitsMessage_OrGenericWhenSilent()
    {
        this.worktreeRemove
            .SetupSequence(c => c.RemoveAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Action<GitWorktreeRemoveOptions>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(Failed("fatal: 'C:\\wt\\x' is not a working tree"))
            .ThrowsAsync(Failed(""));
        var manager = this.Create();

        var withText = await manager.RemoveAsync("C:\\repo", "C:\\wt\\x", CancellationToken.None);
        var silent = await manager.RemoveAsync("C:\\repo", "C:\\wt\\x", CancellationToken.None);

        await Assert.That(withText.Error).IsEqualTo("fatal: 'C:\\wt\\x' is not a working tree");
        await Assert.That(silent.Error).IsEqualTo("git worktree remove failed.");
    }

    // --- CheckoutSubmodulesAsync

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task CheckoutSubmodules_PassesRecursiveAndCallback(bool recursive)
    {
        GitSubmoduleUpdateOptions? options = null;
        this.submoduleUpdate
            .Setup(c => c.UpdateAsync("C:\\wt", It.IsAny<Action<GitSubmoduleUpdateOptions>?>(), It.IsAny<CancellationToken>()))
            .Callback((string _, Action<GitSubmoduleUpdateOptions>? configure, CancellationToken _) =>
            {
                options = new GitSubmoduleUpdateOptions();
                configure?.Invoke(options);
            })
            .Returns(Task.CompletedTask);
        Action<string> callback = _ => { };

        var result = await this.Create().CheckoutSubmodulesAsync("C:\\wt", recursive, callback, CancellationToken.None);

        await Assert.That(result.Success).IsTrue();
        await Assert.That(options!.Recursive).IsEqualTo(recursive);
        await Assert.That(options.OnOutputLine).IsEqualTo(callback);
    }

    [Test]
    public async Task CheckoutSubmodules_Failure_ReturnsGitsMessage()
    {
        this.submoduleUpdate
            .Setup(c => c.UpdateAsync(It.IsAny<string>(), It.IsAny<Action<GitSubmoduleUpdateOptions>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(Failed("fatal: clone of 'x' failed"));

        var result = await this.Create().CheckoutSubmodulesAsync("C:\\wt", false, null, CancellationToken.None);

        await Assert.That(result.Success).IsFalse();
        await Assert.That(result.Error).IsEqualTo("fatal: clone of 'x' failed");
    }
}
