# src/MultiClod.App/SessionScope/SessionPanelAvailability.cs

- SessionPanelAvailability · class · L14-L48 — internal readonly record struct SessionPanelAvailability(bool HasMemories, bool HasContextSkills, bool HasOutputStyles)
- Compute · method · L16-L23 — public static SessionPanelAvailability Compute(string workingDirectory)
- HasAnyMemoryFile · method · L29-L30 — internal static bool HasAnyMemoryFile(string memoryDirectory) =>
- HasContextOrSkills · method · L32-L33 — internal static bool HasContextOrSkills(string repoRoot) =>
- HasAnySkill · method · L35-L40 — private static bool HasAnySkill(string repoRoot)
- HasAnyOutputStyle · method · L42-L47 — internal static bool HasAnyOutputStyle(string repoRoot)
