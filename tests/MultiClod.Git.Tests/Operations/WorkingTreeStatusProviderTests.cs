using Moq;
using MultiClod.Git;
using MultiClod.Git.Commands;
using MultiClod.Git.Operations;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.Git.Tests.Operations;

public sealed class WorkingTreeStatusProviderTests
{
    private const string Folder = "C:\\repo";

    private readonly Mock<IGitSubmoduleStatus> submoduleStatus = new();
    private readonly Mock<IGitStatusPorcelain> statusPorcelain = new();
    private readonly Mock<IGitBranchContains> branchContains = new();
    private readonly Mock<IGitRevParseHead> revParseHead = new();

    // Porcelain lines per (folder, ignoreSubmodules); a missing key means a clean tree.
    private readonly Dictionary<(string Folder, bool IgnoreSubmodules), string[]> porcelain = [];

    // Remote branches containing a commit; a missing key means "no remote has it" (unpushed).
    private readonly Dictionary<string, string[]> containing = [];

    public WorkingTreeStatusProviderTests()
    {
        this.statusPorcelain
            .Setup(c => c.StatusAsync(It.IsAny<string>(), It.IsAny<Action<GitStatusPorcelainOptions>?>(), It.IsAny<CancellationToken>()))
            .Returns((string folder, Action<GitStatusPorcelainOptions>? configure, CancellationToken _) =>
            {
                var options = new GitStatusPorcelainOptions();
                configure?.Invoke(options);
                IReadOnlyList<string> lines = this.porcelain.GetValueOrDefault((folder, options.IgnoreSubmodules)) ?? [];
                return Task.FromResult(lines);
            });

        this.branchContains
            .Setup(c => c.RemoteBranchesContainingAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns((string _, string commit, CancellationToken _) =>
            {
                IReadOnlyList<string> branches = this.containing.GetValueOrDefault(commit) ?? [];
                return Task.FromResult(branches);
            });

        this.revParseHead
            .Setup(c => c.HeadAsync(Folder, It.IsAny<CancellationToken>()))
            .ReturnsAsync("headsha");
    }

    private WorkingTreeStatusProvider Create() =>
        new(this.submoduleStatus.Object, this.statusPorcelain.Object, this.branchContains.Object, this.revParseHead.Object);

    private void WithSubmodules(params GitSubmoduleStatusEntry[] entries)
    {
        this.submoduleStatus
            .Setup(c => c.StatusAsync(Folder, It.IsAny<Action<GitSubmoduleStatusOptions>?>(), It.IsAny<CancellationToken>()))
            .Returns((string _, Action<GitSubmoduleStatusOptions>? configure, CancellationToken _) =>
            {
                var options = new GitSubmoduleStatusOptions();
                configure?.Invoke(options);

                // The walk must be recursive; a non-async lambda can't await an assertion, so fail loudly.
                if (!options.Recursive)
                {
                    throw new InvalidOperationException("The status walk must request recursive submodule status.");
                }

                return Task.FromResult<IReadOnlyList<GitSubmoduleStatusEntry>>(entries);
            });
    }

    private static GitSubmoduleStatusEntry Sub(string path, string commit, GitSubmoduleState state = GitSubmoduleState.UpToDate) =>
        new(state, commit, path);

    private static string SubFolder(string path) => Path.Combine(Folder, path);

    [Test]
    public async Task CleanPushedRepoWithoutSubmodules_IsNotDirtyOrUnpushed()
    {
        this.WithSubmodules();
        this.containing["headsha"] = ["origin/main"];

        var status = await this.Create().GetStatusAsync(Folder, null, CancellationToken.None);

        await Assert.That(status.IsDirty).IsFalse();
        await Assert.That(status.IsDirtyIgnoringSubmoduleRefs).IsFalse();
        await Assert.That(status.HasUnpushedCommits).IsFalse();
        await Assert.That(status.DirtySubmodulePaths).IsEmpty();
        await Assert.That(status.UnpushedSubmodulePaths).IsEmpty();
    }

    [Test]
    public async Task FolderWithChanges_IsDirty()
    {
        this.WithSubmodules();
        this.containing["headsha"] = ["origin/main"];
        this.porcelain[(Folder, false)] = ["?? a"];
        this.porcelain[(Folder, true)] = ["?? a"];

        var status = await this.Create().GetStatusAsync(Folder, null, CancellationToken.None);

        await Assert.That(status.IsDirty).IsTrue();
        await Assert.That(status.IsDirtyIgnoringSubmoduleRefs).IsTrue();
    }

    [Test]
    public async Task OnlySubmodulePointerChanged_IsDirtyButNotDirtyIgnoringSubmoduleRefs()
    {
        this.WithSubmodules();
        this.containing["headsha"] = ["origin/main"];
        this.porcelain[(Folder, false)] = [" M libs/sub"];

        var status = await this.Create().GetStatusAsync(Folder, null, CancellationToken.None);

        await Assert.That(status.IsDirty).IsTrue();
        await Assert.That(status.IsDirtyIgnoringSubmoduleRefs).IsFalse();
    }

    [Test]
    public async Task DirtyInitializedSubmodule_IsListed()
    {
        this.WithSubmodules(Sub("libs/sub", "subsha"));
        this.containing["headsha"] = ["origin/main"];
        this.containing["subsha"] = ["origin/main"];
        this.porcelain[(SubFolder("libs/sub"), false)] = ["?? z"];

        var status = await this.Create().GetStatusAsync(Folder, null, CancellationToken.None);

        await Assert.That(status.DirtySubmodulePaths).IsEquivalentTo(["libs/sub"]);
        await Assert.That(status.UnpushedSubmodulePaths).IsEmpty();
    }

    [Test]
    public async Task SubmoduleCommitOnNoRemoteBranch_IsUnpushedEvenWithoutAnUpstream()
    {
        // A freshly checked-out submodule is on a detached HEAD with no upstream; reachability from any
        // remote-tracking branch is the check, so the commit not being on one is what flags it.
        this.WithSubmodules(Sub("libs/sub", "subsha"));
        this.containing["headsha"] = ["origin/main"];

        var status = await this.Create().GetStatusAsync(Folder, null, CancellationToken.None);

        await Assert.That(status.UnpushedSubmodulePaths).IsEquivalentTo(["libs/sub"]);
        await Assert.That(status.HasUnpushedCommits).IsFalse();
    }

    [Test]
    public async Task HeadOnNoRemoteBranch_HasUnpushedCommits()
    {
        this.WithSubmodules();

        var status = await this.Create().GetStatusAsync(Folder, null, CancellationToken.None);

        await Assert.That(status.HasUnpushedCommits).IsTrue();
    }

    [Test]
    public async Task HeadUnresolvable_IsNotReportedUnpushed()
    {
        this.WithSubmodules();
        this.revParseHead
            .Setup(c => c.HeadAsync(Folder, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new GitCommandFailedException(["rev-parse", "HEAD"], new CliResult(128, string.Empty, "fatal: ambiguous argument 'HEAD'")));

        var status = await this.Create().GetStatusAsync(Folder, null, CancellationToken.None);

        await Assert.That(status.HasUnpushedCommits).IsFalse();
    }

    [Test]
    public async Task UninitializedSubmodules_AreSkippedAndExcludedFromProgressTotal()
    {
        this.WithSubmodules(
            Sub("libs/a", "a1"),
            Sub("libs/b", "b1", GitSubmoduleState.Uninitialized),
            Sub("libs/c", "c1", GitSubmoduleState.CommitDiffers),
            Sub("libs/d", "d1"),
            Sub("libs/e", "e1", GitSubmoduleState.Conflicted));
        this.containing["headsha"] = ["origin/main"];
        var progress = new RecordingProgress();

        await this.Create().GetStatusAsync(Folder, progress, CancellationToken.None);

        // Four initialized entries (a, c, d, e); the uninitialized one is not counted.
        await Assert.That(progress.Reports.Select(r => r.Total)).IsEquivalentTo([4, 4, 4, 4]);
        await Assert.That(progress.Reports.Select(r => r.Index)).IsEquivalentTo([1, 2, 3, 4]);
        await Assert.That(progress.Reports.Select(r => r.RelativePath)).IsEquivalentTo(["libs/a", "libs/c", "libs/d", "libs/e"]);
    }

    [Test]
    public async Task UninitializedSubmodule_IsNeverCheckedForChanges()
    {
        this.WithSubmodules(Sub("libs/b", "b1", GitSubmoduleState.Uninitialized));
        this.containing["headsha"] = ["origin/main"];

        await this.Create().GetStatusAsync(Folder, null, CancellationToken.None);

        this.statusPorcelain.Verify(
            c => c.StatusAsync(SubFolder("libs/b"), It.IsAny<Action<GitStatusPorcelainOptions>?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task SubmoduleListingFails_IsTreatedAsNoSubmodules()
    {
        this.submoduleStatus
            .Setup(c => c.StatusAsync(Folder, It.IsAny<Action<GitSubmoduleStatusOptions>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new GitCommandFailedException(["submodule", "status"], new CliResult(128, string.Empty, "fatal")));
        this.containing["headsha"] = ["origin/main"];

        var status = await this.Create().GetStatusAsync(Folder, null, CancellationToken.None);

        await Assert.That(status.DirtySubmodulePaths).IsEmpty();
    }

    [Test]
    public async Task CancelledBetweenSubmodules_StopsWalking()
    {
        this.WithSubmodules(Sub("libs/a", "a1"), Sub("libs/b", "b1"));
        using var cts = new CancellationTokenSource();
        var progress = new RecordingProgress(onReport: _ => cts.Cancel());

        await Assert.That(async () => await this.Create().GetStatusAsync(Folder, progress, cts.Token)).Throws<OperationCanceledException>();

        // Cancelled during the first submodule's report: the second is never started.
        await Assert.That(progress.Reports).Count().IsEqualTo(1);
    }

    [Test]
    public async Task CancellationDuringACommand_Propagates()
    {
        this.WithSubmodules();
        this.statusPorcelain
            .Setup(c => c.StatusAsync(Folder, It.IsAny<Action<GitStatusPorcelainOptions>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException());

        await Assert.That(async () => await this.Create().GetStatusAsync(Folder, null, CancellationToken.None)).Throws<OperationCanceledException>();
    }

    // IProgress<T> that records synchronously (Progress<T> posts to a SynchronizationContext).
    private sealed class RecordingProgress(Action<WorktreeCheckProgress>? onReport = null) : IProgress<WorktreeCheckProgress>
    {
        public List<WorktreeCheckProgress> Reports { get; } = [];

        public void Report(WorktreeCheckProgress value)
        {
            this.Reports.Add(value);
            onReport?.Invoke(value);
        }
    }
}
