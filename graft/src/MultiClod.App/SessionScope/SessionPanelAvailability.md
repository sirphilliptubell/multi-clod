# src/MultiClod.App/SessionScope/SessionPanelAvailability.cs

- SessionPanelAvailability · class · L20-L54 — internal readonly record struct SessionPanelAvailability(bool HasMemories, bool HasContextSkills, bool HasOutputStyles, string? RepoRoot = null)
- ComputeAsync · method · L22-L29 — public static async Task<SessionPanelAvailability> ComputeAsync(IRepositoryInspector repository, string workingDirectory, CancellationToken cancellationToken = default)
- HasAnyMemoryFile · method · L35-L36 — internal static bool HasAnyMemoryFile(string memoryDirectory) =>
- HasContextOrSkills · method · L38-L39 — internal static bool HasContextOrSkills(string repoRoot) =>
- HasAnySkill · method · L41-L46 — private static bool HasAnySkill(string repoRoot)
- HasAnyOutputStyle · method · L48-L53 — internal static bool HasAnyOutputStyle(string repoRoot)
