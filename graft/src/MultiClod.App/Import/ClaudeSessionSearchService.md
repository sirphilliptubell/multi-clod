# src/MultiClod.App/Import/ClaudeSessionSearchService.cs

- ClaudeSessionSearchService · class · L15-L300 — internal sealed class ClaudeSessionSearchService
- ClaudeSessionSearchService · method · L19-L22 — public ClaudeSessionSearchService(string projectsRootDirectory)
- SearchAsync · method · L24-L87 — public async Task<IReadOnlyList<ClaudeSessionSearchResult>> SearchAsync(
- CandidateFile · class · L89-L95 — private sealed record CandidateFile(
- EnumerateCandidateFiles · method · L106-L138 — private static List<CandidateFile> EnumerateCandidateFiles(string root)
- AddMainSessionCandidate · method · L140-L149 — private static void AddMainSessionCandidate(List<CandidateFile> candidates, string projectDirectoryName, string filePath)
- AddSubagentCandidates · method · L151-L177 — private static void AddSubagentCandidates(List<CandidateFile> candidates, string projectDir, string projectDirectoryName, string sessionDir)
- TryGetLastWriteTime · method · L179-L189 — private static DateTime TryGetLastWriteTime(string path)
- TryGetEntries · method · L191-L203 — private static bool TryGetEntries(string path, Func<string, string[]> getEntries, out string[] entries)
- FileContainsAllWordsAsync · method · L205-L237 — private static async Task<bool> FileContainsAllWordsAsync(string path, string[] words, CancellationToken cancellationToken)
- ExtractCwdAndLastAiTitleAsync · method · L244-L270 — private static async Task<(string? Cwd, string? AiTitle)> ExtractCwdAndLastAiTitleAsync(string mainSessionFilePath, CancellationToken cancellationToken)
- TryReadMetaDescriptionAsync · method · L272-L283 — private static async Task<string?> TryReadMetaDescriptionAsync(string metaJsonPath, CancellationToken cancellationToken)
- TryGetStringProperty · method · L285-L299 — private static string? TryGetStringProperty(string json, string propertyName)
