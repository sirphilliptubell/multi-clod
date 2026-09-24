# src/MultiClod.App/Git/IGitRepository.cs

- IGitRepository · interface · L12-L63 — internal interface IGitRepository
- TryGetRepoRoot · method · L14-L14 — bool TryGetRepoRoot(string folder, out string repoRoot);
- GetLocalBranches · method · L16-L16 — IReadOnlyList<string> GetLocalBranches(string repoRoot);
- GetRemoteBranches · method · L18-L18 — IReadOnlyList<string> GetRemoteBranches(string repoRoot);
- GetDefaultRemoteBranch · method · L20-L20 — string? GetDefaultRemoteBranch(string repoRoot);
- GetCurrentBranch · method · L22-L22 — string? GetCurrentBranch(string repoRoot);
- IsLinkedWorktree · method · L28-L28 — bool IsLinkedWorktree(string folder);
- GetMainRepoRoot · method · L35-L35 — string? GetMainRepoRoot(string folder);
- GetWorkingTreeStatus · method · L45-L45 — WorkingTreeStatus GetWorkingTreeStatus(string folder, IProgress<WorktreeCheckProgress>? progress, CancellationToken cancellationToken);
- GetRepositoryName · method · L53-L53 — string GetRepositoryName(string folder);
- GetTopLevelSubmoduleCount · method · L62-L62 — int GetTopLevelSubmoduleCount(string folder);
- WorkingTreeStatus · class · L73-L78 — internal readonly record struct WorkingTreeStatus(
- WorktreeCheckProgress · class · L85-L85 — internal readonly record struct WorktreeCheckProgress(string RelativePath, int Index, int Total);
