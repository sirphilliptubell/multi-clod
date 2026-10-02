using MultiClod.Git;
using MultiClod.Git.Commands;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.Git.Tests.Commands;

public sealed class GitInvokerTests
{
    [Test]
    public async Task RunAsync_ZeroExit_ReturnsResult()
    {
        var runner = RunnerMock.Succeeding("out");

        var result = await GitInvoker.RunAsync(runner.Object, "C:\\repo", ["status"], null, CancellationToken.None);

        await Assert.That(result.StandardOutput).IsEqualTo("out");
        await Assert.That(runner.Single.Executable).IsEqualTo("git");
        await Assert.That(runner.Single.WorkingDirectory).IsEqualTo("C:\\repo");
        await Assert.That(runner.Single.OnOutputLine).IsNull();
    }

    [Test]
    public async Task RunAsync_NonZeroExit_ThrowsWithExitCodeAndStandardError()
    {
        var runner = RunnerMock.Failing(128, "fatal: not a git repository");

        var exception = await Assert.That(async () => await GitInvoker.RunAsync(runner.Object, "C:\\repo", ["status"], null, CancellationToken.None))
            .Throws<GitCommandFailedException>();

        await Assert.That(exception!.ExitCode).IsEqualTo(128);
        await Assert.That(exception.StandardError).IsEqualTo("fatal: not a git repository");
        await Assert.That(exception.Message).Contains("fatal: not a git repository");
    }

    [Test]
    public async Task RunAsync_WithCallback_UsesStreamingOverloadAndForwardsLines()
    {
        var runner = RunnerMock.Succeeding().Emitting("one", "two");
        var lines = new List<string>();

        await GitInvoker.RunAsync(runner.Object, "C:\\repo", ["status"], lines.Add, CancellationToken.None);

        await Assert.That(runner.Single.OnOutputLine).IsNotNull();
        await Assert.That(lines).IsEquivalentTo(["one", "two"]);
    }

    [Test]
    public async Task RunAsync_StreamingFailure_StillCarriesCollectedStandardError()
    {
        var runner = RunnerMock.Failing(1, "boom").Emitting("line");

        var exception = await Assert.That(async () => await GitInvoker.RunAsync(runner.Object, "C:\\repo", ["x"], _ => { }, CancellationToken.None))
            .Throws<GitCommandFailedException>();

        await Assert.That(exception!.StandardError).IsEqualTo("boom");
    }

    [Test]
    public async Task SplitLines_TrimsEntriesAndDropsBlanks()
    {
        await Assert.That(GitInvoker.SplitLines("  a\r\n\r\n  b  \n")).IsEquivalentTo(["a", "b"]);
    }

    [Test]
    public async Task SplitLines_WithoutTrim_KeepsLeadingCharacterAndStripsCarriageReturn()
    {
        await Assert.That(GitInvoker.SplitLines(" x\r\n-y\n", trimEntries: false)).IsEquivalentTo([" x", "-y"]);
    }
}
