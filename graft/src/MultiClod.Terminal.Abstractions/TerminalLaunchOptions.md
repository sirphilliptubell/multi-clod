# src/MultiClod.Terminal.Abstractions/TerminalLaunchOptions.cs

- TerminalLaunchOptions · class · L3-L14 — public sealed class TerminalLaunchOptions
- CommandLine · variable · L7-L7 — public string CommandLine { get; init; } = "cmd.exe /c claude";
- WorkingDirectory · variable · L9-L9 — public required string WorkingDirectory { get; init; }
- InitialRows · variable · L11-L11 — public uint InitialRows { get; init; } = 30;
- InitialColumns · variable · L13-L13 — public uint InitialColumns { get; init; } = 120;
