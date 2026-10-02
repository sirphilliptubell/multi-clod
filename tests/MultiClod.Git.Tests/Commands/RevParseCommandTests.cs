using MultiClod.Git.Commands;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.Git.Tests.Commands;

public sealed class RevParseCommandTests
{
    [Test]
    public async Task ShowToplevel_PassesArgsAndTrimsOutput()
    {
        var runner = RunnerMock.Succeeding("C:/repo\n");

        var result = await new GitShowToplevel(runner.Object).ShowToplevelAsync("C:\\repo\\sub", CancellationToken.None);

        await Assert.That(result).IsEqualTo("C:/repo");
        await Assert.That(runner.Single.Args).IsEquivalentTo(["rev-parse", "--show-toplevel"]);
        await Assert.That(runner.Single.WorkingDirectory).IsEqualTo("C:\\repo\\sub");
    }

    [Test]
    public async Task GitDir_PassesArgsAndTrimsOutput()
    {
        var runner = RunnerMock.Succeeding(".git\n");

        var result = await new GitRevParseGitDir(runner.Object).GitDirAsync("C:\\repo", CancellationToken.None);

        await Assert.That(result).IsEqualTo(".git");
        await Assert.That(runner.Single.Args).IsEquivalentTo(["rev-parse", "--git-dir"]);
    }

    [Test]
    public async Task CommonDir_PassesArgsAndTrimsOutput()
    {
        var runner = RunnerMock.Succeeding("C:/repo/.git\n");

        var result = await new GitRevParseCommonDir(runner.Object).CommonDirAsync("C:\\wt", CancellationToken.None);

        await Assert.That(result).IsEqualTo("C:/repo/.git");
        await Assert.That(runner.Single.Args).IsEquivalentTo(["rev-parse", "--git-common-dir"]);
    }

    [Test]
    public async Task Head_PassesArgsAndTrimsOutput()
    {
        var runner = RunnerMock.Succeeding("f39b56e83b7a41d80bcb2106c6711aa7e9788126\n");

        var result = await new GitRevParseHead(runner.Object).HeadAsync("C:\\repo", CancellationToken.None);

        await Assert.That(result).IsEqualTo("f39b56e83b7a41d80bcb2106c6711aa7e9788126");
        await Assert.That(runner.Single.Args).IsEquivalentTo(["rev-parse", "HEAD"]);
    }

    [Test]
    [Arguments("HEAD", "main")]
    [Arguments("refs/remotes/origin/HEAD", "origin/main")]
    public async Task SymbolicRef_PassesReferenceAndTrimsOutput(string reference, string output)
    {
        var runner = RunnerMock.Succeeding(output + "\n");

        var result = await new GitSymbolicRef(runner.Object).ResolveAsync("C:\\repo", reference, CancellationToken.None);

        await Assert.That(result).IsEqualTo(output);
        await Assert.That(runner.Single.Args).IsEquivalentTo(["symbolic-ref", "--short", reference]);
    }

    [Test]
    public async Task SymbolicRef_NotSymbolic_Throws()
    {
        var runner = RunnerMock.Failing(128, "fatal: ref refs/remotes/origin/HEAD is not a symbolic ref");

        await Assert.That(async () => await new GitSymbolicRef(runner.Object).ResolveAsync("C:\\repo", "refs/remotes/origin/HEAD", CancellationToken.None))
            .Throws<GitCommandFailedException>();
    }
}
