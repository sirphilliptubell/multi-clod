# src/MultiClod.App/Context/ClaudeConfigDirectory.cs

- ClaudeConfigDirectory · class · L12-L19 — internal static class ClaudeConfigDirectory
- Root · variable · L14-L16 — public static string Root { get; } = Environment.GetEnvironmentVariable("CLAUDE_CONFIG_DIR") is { Length: > 0 } overridden
- ClaudeMdPath · variable · L18-L18 — public static string ClaudeMdPath { get; } = Path.Combine(Root, "CLAUDE.md");
