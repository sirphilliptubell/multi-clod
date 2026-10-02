using Moq;
using MultiClod.Git;

namespace MultiClod.Git.Tests;

/// <summary>One call a command made to <see cref="ICliRunner"/>.</summary>
internal sealed record RecordedRun(string Executable, string[] Args, string WorkingDirectory, Action<string>? OnOutputLine);

/// <summary>
/// A Moq <see cref="ICliRunner"/> that returns one canned result for every call and records what it was asked
/// to run, so tests can assert exact argument lists without a git process.
/// </summary>
internal sealed class RunnerMock
{
    private string[] emittedLines = [];

    private RunnerMock(CliResult result)
    {
        this.Mock = new Mock<ICliRunner>(MockBehavior.Strict);

        this.Mock
            .Setup(r => r.RunAsync(It.IsAny<string>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns((string exe, IReadOnlyList<string> args, string wd, CancellationToken _) =>
            {
                this.Runs.Add(new RecordedRun(exe, [.. args], wd, null));
                return Task.FromResult(result);
            });

        this.Mock
            .Setup(r => r.RunAsync(It.IsAny<string>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<string>(), It.IsAny<Action<string>>(), It.IsAny<CancellationToken>()))
            .Returns((string exe, IReadOnlyList<string> args, string wd, Action<string> onLine, CancellationToken _) =>
            {
                this.Runs.Add(new RecordedRun(exe, [.. args], wd, onLine));
                foreach (var line in this.emittedLines)
                {
                    onLine(line);
                }

                return Task.FromResult(result);
            });
    }

    public Mock<ICliRunner> Mock { get; }

    public ICliRunner Object => this.Mock.Object;

    public List<RecordedRun> Runs { get; } = [];

    /// <summary>The only run made; fails the test if there was not exactly one.</summary>
    public RecordedRun Single => this.Runs.Single();

    public static RunnerMock Succeeding(string standardOutput = "", string standardError = "") =>
        new(new CliResult(0, standardOutput, standardError));

    public static RunnerMock Failing(int exitCode, string standardError, string standardOutput = "") =>
        new(new CliResult(exitCode, standardOutput, standardError));

    /// <summary>Makes the streaming overload deliver these lines to its callback before returning.</summary>
    public RunnerMock Emitting(params string[] lines)
    {
        this.emittedLines = lines;
        return this;
    }
}
