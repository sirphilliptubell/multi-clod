using MultiClod.Git;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.Git.Tests;

// These tests deliberately use no git: a missing executable and a missing directory are the two
// runner failures that can be exercised on any machine.
public sealed class CliRunnerTests
{
    [Test]
    public async Task RunAsync_MissingExecutable_ThrowsGitNotFound()
    {
        var runner = new CliRunner();

        await Assert.That(async () => await runner.RunAsync(
                "multi-clod-definitely-not-an-executable",
                [],
                Environment.CurrentDirectory,
                CancellationToken.None))
            .Throws<GitNotFoundException>();
    }

    [Test]
    public async Task RunAsync_MissingExecutable_StreamingOverload_ThrowsGitNotFound()
    {
        var runner = new CliRunner();

        await Assert.That(async () => await runner.RunAsync(
                "multi-clod-definitely-not-an-executable",
                [],
                Environment.CurrentDirectory,
                _ => { },
                CancellationToken.None))
            .Throws<GitNotFoundException>();
    }

    [Test]
    public async Task RunAsync_MissingWorkingDirectory_ThrowsWorkingDirectoryNotFound()
    {
        var runner = new CliRunner();
        var missing = Path.Combine(Path.GetTempPath(), "multi-clod-missing-" + Guid.NewGuid().ToString("N"));

        var exception = await Assert.That(async () => await runner.RunAsync(
                "cmd.exe",
                ["/c", "exit", "0"],
                missing,
                CancellationToken.None))
            .Throws<GitWorkingDirectoryNotFoundException>();

        await Assert.That(exception!.WorkingDirectory).IsEqualTo(missing);
    }

    [Test]
    public async Task RunAsync_NonZeroExit_IsReturnedNotThrown()
    {
        var runner = new CliRunner();

        var result = await runner.RunAsync("cmd.exe", ["/c", "exit", "3"], Environment.CurrentDirectory, CancellationToken.None);

        await Assert.That(result.ExitCode).IsEqualTo(3);
        await Assert.That(result.Success).IsFalse();
    }

    [Test]
    public async Task RunAsync_Streaming_DeliversLinesAndStillBuffersOutput()
    {
        var runner = new CliRunner();
        var lines = new List<string>();

        var result = await runner.RunAsync(
            "cmd.exe",
            ["/c", "echo first&& echo second"],
            Environment.CurrentDirectory,
            lines.Add,
            CancellationToken.None);

        await Assert.That(lines).IsEquivalentTo(["first", "second"]);
        await Assert.That(result.StandardOutput).Contains("first");
        await Assert.That(result.StandardOutput).Contains("second");
        await Assert.That(result.Success).IsTrue();
    }
}
