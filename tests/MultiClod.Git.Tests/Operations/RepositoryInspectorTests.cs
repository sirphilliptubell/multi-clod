using Moq;
using MultiClod.Git;
using MultiClod.Git.Commands;
using MultiClod.Git.Operations;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.Git.Tests.Operations;

public sealed class RepositoryInspectorTests
{
    private readonly Mock<IGitShowToplevel> showToplevel = new();
    private readonly Mock<IGitListLocalBranches> localBranches = new();
    private readonly Mock<IGitListRemoteBranches> remoteBranches = new();
    private readonly Mock<IGitSymbolicRef> symbolicRef = new();
    private readonly Mock<IGitRevParseGitDir> gitDir = new();
    private readonly Mock<IGitRevParseCommonDir> commonDir = new();
    private readonly Mock<IGitRemoteGetUrl> remoteGetUrl = new();
    private readonly Mock<IGitSubmoduleStatus> submoduleStatus = new();

    private RepositoryInspector Create() => new(
        this.showToplevel.Object,
        this.localBranches.Object,
        this.remoteBranches.Object,
        this.symbolicRef.Object,
        this.gitDir.Object,
        this.commonDir.Object,
        this.remoteGetUrl.Object,
        this.submoduleStatus.Object);

    private static GitCommandFailedException Failed(int exitCode = 128, string stderr = "fatal") =>
        new(["x"], new CliResult(exitCode, string.Empty, stderr));

    // --- TryGetRepoRoot

    [Test]
    public async Task TryGetRepoRoot_ConvertsForwardSlashesToBackslashes()
    {
        this.showToplevel.Setup(c => c.ShowToplevelAsync("C:\\repo\\sub", It.IsAny<CancellationToken>())).ReturnsAsync("C:/repo");

        var root = await this.Create().TryGetRepoRootAsync("C:\\repo\\sub", CancellationToken.None);

        await Assert.That(root).IsEqualTo("C:\\repo");
    }

    [Test]
    public async Task TryGetRepoRoot_NotARepository_ReturnsNull()
    {
        this.showToplevel.Setup(c => c.ShowToplevelAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ThrowsAsync(Failed());

        await Assert.That(await this.Create().TryGetRepoRootAsync("C:\\nope", CancellationToken.None)).IsNull();
    }

    [Test]
    public async Task TryGetRepoRoot_FolderVanished_ReturnsNull()
    {
        this.showToplevel.Setup(c => c.ShowToplevelAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new GitWorkingDirectoryNotFoundException("C:\\gone", new DirectoryNotFoundException()));

        await Assert.That(await this.Create().TryGetRepoRootAsync("C:\\gone", CancellationToken.None)).IsNull();
    }

    [Test]
    public async Task TryGetRepoRoot_GitMissing_ReturnsNull()
    {
        this.showToplevel.Setup(c => c.ShowToplevelAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new GitNotFoundException(new InvalidOperationException()));

        await Assert.That(await this.Create().TryGetRepoRootAsync("C:\\repo", CancellationToken.None)).IsNull();
    }

    [Test]
    [Arguments("")]
    [Arguments("   ")]
    public async Task TryGetRepoRoot_BlankFolder_ReturnsNullWithoutRunningGit(string folder)
    {
        await Assert.That(await this.Create().TryGetRepoRootAsync(folder, CancellationToken.None)).IsNull();

        this.showToplevel.VerifyNoOtherCalls();
    }

    [Test]
    public async Task TryGetRepoRoot_Cancellation_Propagates()
    {
        this.showToplevel.Setup(c => c.ShowToplevelAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ThrowsAsync(new OperationCanceledException());

        await Assert.That(async () => await this.Create().TryGetRepoRootAsync("C:\\repo", CancellationToken.None)).Throws<OperationCanceledException>();
    }

    [Test]
    public async Task TryGetRepoRoot_UnexpectedFailure_Propagates()
    {
        this.showToplevel.Setup(c => c.ShowToplevelAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("bug"));

        await Assert.That(async () => await this.Create().TryGetRepoRootAsync("C:\\repo", CancellationToken.None)).Throws<InvalidOperationException>();
    }

    // --- Branches

    [Test]
    public async Task GetLocalBranches_ReturnsCommandResult_AndEmptyOnFailure()
    {
        this.localBranches.SetupSequence(c => c.ListAsync("C:\\repo", It.IsAny<CancellationToken>()))
            .ReturnsAsync(["main", "dev"])
            .ThrowsAsync(Failed());

        var inspector = this.Create();

        await Assert.That(await inspector.GetLocalBranchesAsync("C:\\repo", CancellationToken.None)).IsEquivalentTo(["main", "dev"]);
        await Assert.That(await inspector.GetLocalBranchesAsync("C:\\repo", CancellationToken.None)).IsEmpty();
    }

    [Test]
    public async Task GetRemoteBranches_ExcludesHeadAliasByFullName()
    {
        // The alias's short name is just "origin" - only the full ref name identifies it.
        this.remoteBranches.Setup(c => c.ListAsync("C:\\repo", It.IsAny<CancellationToken>())).ReturnsAsync(
        [
            new GitRemoteBranch("refs/remotes/origin/HEAD", "origin"),
            new GitRemoteBranch("refs/remotes/origin/main", "origin/main"),
            new GitRemoteBranch("refs/remotes/origin/feature/x", "origin/feature/x"),
        ]);

        var branches = await this.Create().GetRemoteBranchesAsync("C:\\repo", CancellationToken.None);

        await Assert.That(branches).IsEquivalentTo(["origin/main", "origin/feature/x"]);
    }

    [Test]
    public async Task GetRemoteBranches_NotARepository_ReturnsEmpty()
    {
        this.remoteBranches.Setup(c => c.ListAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ThrowsAsync(Failed());

        await Assert.That(await this.Create().GetRemoteBranchesAsync("C:\\x", CancellationToken.None)).IsEmpty();
    }

    [Test]
    public async Task GetDefaultRemoteBranch_ResolvesOriginHead_NullWhenUnset()
    {
        this.symbolicRef.SetupSequence(c => c.ResolveAsync("C:\\repo", "refs/remotes/origin/HEAD", It.IsAny<CancellationToken>()))
            .ReturnsAsync("origin/main")
            .ThrowsAsync(Failed());

        var inspector = this.Create();

        await Assert.That(await inspector.GetDefaultRemoteBranchAsync("C:\\repo", CancellationToken.None)).IsEqualTo("origin/main");
        await Assert.That(await inspector.GetDefaultRemoteBranchAsync("C:\\repo", CancellationToken.None)).IsNull();
    }

    [Test]
    public async Task GetCurrentBranch_ResolvesHead_NullWhenDetached()
    {
        this.symbolicRef.SetupSequence(c => c.ResolveAsync("C:\\repo", "HEAD", It.IsAny<CancellationToken>()))
            .ReturnsAsync("feature")
            .ThrowsAsync(Failed());

        var inspector = this.Create();

        await Assert.That(await inspector.GetCurrentBranchAsync("C:\\repo", CancellationToken.None)).IsEqualTo("feature");
        await Assert.That(await inspector.GetCurrentBranchAsync("C:\\repo", CancellationToken.None)).IsNull();
    }

    // --- Linked worktree

    [Test]
    [Arguments(".git", ".git", false)]
    [Arguments("C:/repo/.git/worktrees/wt", "C:/repo/.git", true)]
    [Arguments("C:/REPO/.git", "c:/repo/.git/", false)]
    [Arguments("C:\\repo\\.git", "C:/repo/.git", false)]
    public async Task IsLinkedWorktree_ComparesGitDirAgainstCommonDir(string gitDirectory, string commonDirectory, bool expected)
    {
        this.gitDir.Setup(c => c.GitDirAsync("C:\\wt", It.IsAny<CancellationToken>())).ReturnsAsync(gitDirectory);
        this.commonDir.Setup(c => c.CommonDirAsync("C:\\wt", It.IsAny<CancellationToken>())).ReturnsAsync(commonDirectory);

        await Assert.That(await this.Create().IsLinkedWorktreeAsync("C:\\wt", CancellationToken.None)).IsEqualTo(expected);
    }

    [Test]
    public async Task IsLinkedWorktree_EitherCommandFails_ReturnsFalse()
    {
        this.gitDir.Setup(c => c.GitDirAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(".git");
        this.commonDir.Setup(c => c.CommonDirAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ThrowsAsync(Failed());

        await Assert.That(await this.Create().IsLinkedWorktreeAsync("C:\\wt", CancellationToken.None)).IsFalse();
    }

    // --- Main repo root

    [Test]
    public async Task GetMainRepoRoot_FromLinkedWorktree_ReturnsMainRootNotWorktree()
    {
        this.commonDir.Setup(c => c.CommonDirAsync("C:\\wt", It.IsAny<CancellationToken>())).ReturnsAsync("C:/repo/.git");

        await Assert.That(await this.Create().GetMainRepoRootAsync("C:\\wt", CancellationToken.None)).IsEqualTo("C:\\repo");
    }

    [Test]
    public async Task GetMainRepoRoot_RelativeCommonDir_IsResolvedAgainstFolder()
    {
        this.commonDir.Setup(c => c.CommonDirAsync("C:\\repo", It.IsAny<CancellationToken>())).ReturnsAsync(".git");

        await Assert.That(await this.Create().GetMainRepoRootAsync("C:\\repo", CancellationToken.None)).IsEqualTo("C:\\repo");
    }

    [Test]
    public async Task GetMainRepoRoot_NotARepository_ReturnsNull()
    {
        this.commonDir.Setup(c => c.CommonDirAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ThrowsAsync(Failed());

        await Assert.That(await this.Create().GetMainRepoRootAsync("C:\\x", CancellationToken.None)).IsNull();
    }

    // --- Repository name

    [Test]
    [Arguments("git@host:org/repo.git", "repo")]
    [Arguments("https://host/org/repo.git", "repo")]
    [Arguments("https://host/org/repo", "repo")]
    [Arguments("https://host/org/repo/", "repo")]
    [Arguments("git@host:repo.git", "repo")]
    [Arguments("ssh://git@host/org/Repo.GIT", "Repo")]
    public async Task GetRepositoryName_ParsesOriginUrl(string url, string expected)
    {
        this.remoteGetUrl.Setup(c => c.GetUrlAsync("C:\\work\\folder", "origin", It.IsAny<CancellationToken>())).ReturnsAsync(url);

        await Assert.That(await this.Create().GetRepositoryNameAsync("C:\\work\\folder", CancellationToken.None)).IsEqualTo(expected);
    }

    [Test]
    public async Task GetRepositoryName_NoOriginRemote_FallsBackToFolderName()
    {
        this.remoteGetUrl.Setup(c => c.GetUrlAsync(It.IsAny<string>(), "origin", It.IsAny<CancellationToken>())).ThrowsAsync(Failed(2, "error: No such remote 'origin'"));

        await Assert.That(await this.Create().GetRepositoryNameAsync("C:\\work\\my-folder\\", CancellationToken.None)).IsEqualTo("my-folder");
    }

    [Test]
    [Arguments("")]
    [Arguments("   ")]
    [Arguments("/")]
    public async Task GetRepositoryName_UnparsableUrl_FallsBackToFolderName(string url)
    {
        this.remoteGetUrl.Setup(c => c.GetUrlAsync(It.IsAny<string>(), "origin", It.IsAny<CancellationToken>())).ReturnsAsync(url);

        await Assert.That(await this.Create().GetRepositoryNameAsync("C:\\work\\my-folder", CancellationToken.None)).IsEqualTo("my-folder");
    }

    // --- Top-level submodule count

    [Test]
    public async Task GetTopLevelSubmoduleCount_CountsEveryEntryIncludingUninitialized_NonRecursive()
    {
        Action<GitSubmoduleStatusOptions>? captured = null;
        this.submoduleStatus
            .Setup(c => c.StatusAsync("C:\\repo", It.IsAny<Action<GitSubmoduleStatusOptions>?>(), It.IsAny<CancellationToken>()))
            .Callback((string _, Action<GitSubmoduleStatusOptions>? configure, CancellationToken _) => captured = configure)
            .ReturnsAsync(
            [
                new GitSubmoduleStatusEntry(GitSubmoduleState.UpToDate, "a", "one"),
                new GitSubmoduleStatusEntry(GitSubmoduleState.Uninitialized, "b", "two"),
            ]);

        var count = await this.Create().GetTopLevelSubmoduleCountAsync("C:\\repo", CancellationToken.None);

        await Assert.That(count).IsEqualTo(2);

        var options = new GitSubmoduleStatusOptions();
        captured?.Invoke(options);
        await Assert.That(options.Recursive).IsFalse();
    }

    [Test]
    public async Task GetTopLevelSubmoduleCount_NotARepository_ReturnsZero()
    {
        this.submoduleStatus
            .Setup(c => c.StatusAsync(It.IsAny<string>(), It.IsAny<Action<GitSubmoduleStatusOptions>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(Failed());

        await Assert.That(await this.Create().GetTopLevelSubmoduleCountAsync("C:\\x", CancellationToken.None)).IsEqualTo(0);
    }
}
