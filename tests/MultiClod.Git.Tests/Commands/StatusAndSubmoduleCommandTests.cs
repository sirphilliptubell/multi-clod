using MultiClod.Git.Commands;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.Git.Tests.Commands;

// Sample output below was captured from real git (2.x) against a throwaway clone with a submodule.
public sealed class StatusAndSubmoduleCommandTests
{
    [Test]
    public async Task StatusPorcelain_Default_HasNoIgnoreFlag()
    {
        var runner = RunnerMock.Succeeding("?? a\n M libs/sub\n");

        var result = await new GitStatusPorcelain(runner.Object).StatusAsync("C:\\repo", null, CancellationToken.None);

        await Assert.That(result).IsEquivalentTo(["?? a", " M libs/sub"]);
        await Assert.That(runner.Single.Args).IsEquivalentTo(["status", "--porcelain"]);
    }

    [Test]
    public async Task StatusPorcelain_IgnoreSubmodules_AddsFlag()
    {
        var runner = RunnerMock.Succeeding("");

        var result = await new GitStatusPorcelain(runner.Object).StatusAsync("C:\\repo", o => o.IgnoreSubmodules = true, CancellationToken.None);

        await Assert.That(result).IsEmpty();
        await Assert.That(runner.Single.Args).IsEquivalentTo(["status", "--porcelain", "--ignore-submodules=all"]);
    }

    [Test]
    public async Task RemoteGetUrl_PassesRemoteAndTrimsOutput()
    {
        var runner = RunnerMock.Succeeding("git@host:org/repo.git\n");

        var result = await new GitRemoteGetUrl(runner.Object).GetUrlAsync("C:\\repo", "origin", CancellationToken.None);

        await Assert.That(result).IsEqualTo("git@host:org/repo.git");
        await Assert.That(runner.Single.Args).IsEquivalentTo(["remote", "get-url", "origin"]);
    }

    [Test]
    public async Task RemoteGetUrl_MissingRemote_Throws()
    {
        var runner = RunnerMock.Failing(2, "error: No such remote 'origin'");

        await Assert.That(async () => await new GitRemoteGetUrl(runner.Object).GetUrlAsync("C:\\repo", "origin", CancellationToken.None))
            .Throws<GitCommandFailedException>();
    }

    [Test]
    public async Task SubmoduleStatus_ParsesEveryStatePrefix()
    {
        var runner = RunnerMock.Succeeding(
            " f39b56e83b7a41d80bcb2106c6711aa7e9788126 libs/ok (heads/main)\n"
            + "+2e8291907d74420a37316a01ab9dc0cd2578d676 libs/moved (heads/main-1-g2e82919)\n"
            + "-aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa libs/missing\n"
            + "Ubbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb libs/conflict (heads/x)\n");

        var result = await new GitSubmoduleStatus(runner.Object).StatusAsync("C:\\repo", null, CancellationToken.None);

        await Assert.That(result).IsEquivalentTo(
        [
            new GitSubmoduleStatusEntry(GitSubmoduleState.UpToDate, "f39b56e83b7a41d80bcb2106c6711aa7e9788126", "libs/ok"),
            new GitSubmoduleStatusEntry(GitSubmoduleState.CommitDiffers, "2e8291907d74420a37316a01ab9dc0cd2578d676", "libs/moved"),
            new GitSubmoduleStatusEntry(GitSubmoduleState.Uninitialized, "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", "libs/missing"),
            new GitSubmoduleStatusEntry(GitSubmoduleState.Conflicted, "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb", "libs/conflict"),
        ]);
        await Assert.That(runner.Single.Args).IsEquivalentTo(["submodule", "status"]);
    }

    [Test]
    public async Task SubmoduleStatus_UpToDateEntryKeepsItsFullSha()
    {
        // The leading space is the state; trimming it first would shorten the sha by one character.
        var runner = RunnerMock.Succeeding(" f39b56e83b7a41d80bcb2106c6711aa7e9788126 libs/sub (heads/main)\n");

        var result = await new GitSubmoduleStatus(runner.Object).StatusAsync("C:\\repo", null, CancellationToken.None);

        await Assert.That(result.Single().Commit).IsEqualTo("f39b56e83b7a41d80bcb2106c6711aa7e9788126");
    }

    [Test]
    public async Task SubmoduleStatus_PathWithSpacesSurvives()
    {
        var runner = RunnerMock.Succeeding(" abc123 my libs/sub module (heads/main)\n");

        var result = await new GitSubmoduleStatus(runner.Object).StatusAsync("C:\\repo", null, CancellationToken.None);

        await Assert.That(result.Single().Path).IsEqualTo("my libs/sub module");
    }

    [Test]
    public async Task SubmoduleStatus_Recursive_AddsFlag()
    {
        var runner = RunnerMock.Succeeding("");

        await new GitSubmoduleStatus(runner.Object).StatusAsync("C:\\repo", o => o.Recursive = true, CancellationToken.None);

        await Assert.That(runner.Single.Args).IsEquivalentTo(["submodule", "status", "--recursive"]);
    }

    [Test]
    public async Task SubmoduleStatus_CrLfOutput_ParsesCleanly()
    {
        var runner = RunnerMock.Succeeding(" abc123 libs/a (heads/main)\r\n-def456 libs/b\r\n");

        var result = await new GitSubmoduleStatus(runner.Object).StatusAsync("C:\\repo", null, CancellationToken.None);

        await Assert.That(result.Select(e => e.Path)).IsEquivalentTo(["libs/a", "libs/b"]);
    }

    [Test]
    public async Task SubmoduleStatus_SkipsUnrecognizedLines()
    {
        var runner = RunnerMock.Succeeding("warning: something\n abc123 libs/a (heads/main)\n");

        var result = await new GitSubmoduleStatus(runner.Object).StatusAsync("C:\\repo", null, CancellationToken.None);

        await Assert.That(result).Count().IsEqualTo(1);
    }

    [Test]
    public async Task SubmoduleUpdate_Default_UsesInitOnly()
    {
        var runner = RunnerMock.Succeeding();

        await new GitSubmoduleUpdate(runner.Object).UpdateAsync("C:\\wt", null, CancellationToken.None);

        await Assert.That(runner.Single.Args).IsEquivalentTo(["submodule", "update", "--init"]);
        await Assert.That(runner.Single.OnOutputLine).IsNull();
    }

    [Test]
    public async Task SubmoduleUpdate_Recursive_AddsFlag()
    {
        var runner = RunnerMock.Succeeding();

        await new GitSubmoduleUpdate(runner.Object).UpdateAsync("C:\\wt", o => o.Recursive = true, CancellationToken.None);

        await Assert.That(runner.Single.Args).IsEquivalentTo(["submodule", "update", "--init", "--recursive"]);
    }

    [Test]
    public async Task SubmoduleUpdate_WithCallback_StreamsLines()
    {
        var runner = RunnerMock.Succeeding().Emitting("Cloning into 'libs/sub'...", "done");
        var lines = new List<string>();

        await new GitSubmoduleUpdate(runner.Object).UpdateAsync("C:\\wt", o => o.OnOutputLine = lines.Add, CancellationToken.None);

        await Assert.That(lines).IsEquivalentTo(["Cloning into 'libs/sub'...", "done"]);
    }

    [Test]
    public async Task SubmoduleUpdate_Failure_ThrowsWithStandardError()
    {
        var runner = RunnerMock.Failing(1, "fatal: clone of 'x' failed");

        var exception = await Assert.That(async () => await new GitSubmoduleUpdate(runner.Object).UpdateAsync("C:\\wt", null, CancellationToken.None))
            .Throws<GitCommandFailedException>();

        await Assert.That(exception!.StandardError).Contains("clone of 'x' failed");
    }
}
