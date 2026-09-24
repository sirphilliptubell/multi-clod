# src/MultiClod.App/Git/GitRepositoryAdapter.cs

- GitRepositoryAdapter · class · L16-L283 — internal sealed class GitRepositoryAdapter : IGitRepository
- TryGetRepoRoot · method · L18-L36 — public bool TryGetRepoRoot(string folder, out string repoRoot)
- GetLocalBranches · method · L38-L42 — public IReadOnlyList<string> GetLocalBranches(string repoRoot)
- GetRemoteBranches · method · L52-L71 — public IReadOnlyList<string> GetRemoteBranches(string repoRoot)
- GetDefaultRemoteBranch · method · L79-L83 — public string? GetDefaultRemoteBranch(string repoRoot)
- GetCurrentBranch · method · L91-L95 — public string? GetCurrentBranch(string repoRoot)
- IsLinkedWorktree · method · L105-L127 — public bool IsLinkedWorktree(string folder)
- GetMainRepoRoot · method · L135-L151 — public string? GetMainRepoRoot(string folder)
- GetWorkingTreeStatus · method · L153-L213 — public WorkingTreeStatus GetWorkingTreeStatus(string folder, IProgress<WorktreeCheckProgress>? progress, CancellationToken cancellationToken)
- GetRepositoryName · method · L215-L224 — public string GetRepositoryName(string folder)
- TryParseRepositoryNameFromRemoteUrl · method · L230-L253 — private static bool TryParseRepositoryNameFromRemoteUrl(string remoteUrl, out string repositoryName)
- GetTopLevelSubmoduleCount · method · L255-L259 — public int GetTopLevelSubmoduleCount(string folder)
- HasPendingChanges · method · L261-L265 — private static bool HasPendingChanges(string folder, CancellationToken cancellationToken, params string[] extraArgs)
- IsUnpushed · method · L273-L277 — private static bool IsUnpushed(string folder, string sha, CancellationToken cancellationToken)
- SplitLines · method · L279-L282 — private static IReadOnlyList<string> SplitLines(string output)
