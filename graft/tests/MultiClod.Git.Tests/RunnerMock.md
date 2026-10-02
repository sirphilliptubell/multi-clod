# tests/MultiClod.Git.Tests/RunnerMock.cs

- RecordedRun · class · L7-L7 — internal sealed record RecordedRun(string Executable, string[] Args, string WorkingDirectory, Action<string>? OnOutputLine);
- RunnerMock · class · L13-L64 — internal sealed class RunnerMock
- RunnerMock · method · L17-L41 — private RunnerMock(CliResult result)
- Mock · variable · L43-L43 — public Mock<ICliRunner> Mock { get; }
- Object · variable · L45-L45 — public ICliRunner Object => this.Mock.Object;
- Runs · variable · L47-L47 — public List<RecordedRun> Runs { get; } = [];
- Single · variable · L50-L50 — public RecordedRun Single => this.Runs.Single();
- Succeeding · method · L52-L53 — public static RunnerMock Succeeding(string standardOutput = "", string standardError = "") =>
- Failing · method · L55-L56 — public static RunnerMock Failing(int exitCode, string standardError, string standardOutput = "") =>
- Emitting · method · L59-L63 — public RunnerMock Emitting(params string[] lines)
