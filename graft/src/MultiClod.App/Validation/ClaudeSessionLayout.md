# src/MultiClod.App/Validation/ClaudeSessionLayout.cs

- ClaudeSessionLayout · class · L11-L41 — internal readonly record struct ClaudeSessionLayout
- SessionDirectory · variable · L15-L15 — public string SessionDirectory { get; }
- SubagentsDirectory · variable · L17-L17 — public string SubagentsDirectory { get; }
- ClaudeSessionLayout · method · L19-L23 — public ClaudeSessionLayout(string sessionDirectory)
- FromMainLogPath · method · L30-L35 — public static ClaudeSessionLayout FromMainLogPath(string mainLogPath)
- EnumerateSubagentFiles · method · L37-L40 — public IEnumerable<string> EnumerateSubagentFiles() =>
