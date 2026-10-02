# src/MultiClod.App/Git/WorktreeSectionModel.cs

- WorktreeSectionModel · class · L17-L97 — internal sealed class WorktreeSectionModel(IRepositoryInspector repository, IWorktreeManager worktrees)
- TryDetectRepoAsync · method · L20-L21 — public Task<string?> TryDetectRepoAsync(string folder, CancellationToken cancellationToken = default) =>
- GetRepositoryNameAsync · method · L29-L30 — public Task<string> GetRepositoryNameAsync(string repoRoot, CancellationToken cancellationToken = default) =>
- ComputeWorktreePath · method · L32-L33 — public string ComputeWorktreePath(string repoRoot, string worktreeName, string repositoryName, string? worktreeRootFolder) =>
- GetBranchOptionsAsync · method · L42-L79 — public async Task<BranchOptions> GetBranchOptionsAsync(string repoRoot, CancellationToken cancellationToken = default)
- CreateWorktreeAsync · method · L81-L90 — public async Task<WorktreeCreateResult> CreateWorktreeAsync(
- RemoteBranchShortName · method · L92-L96 — private static string RemoteBranchShortName(string remoteBranch)
- BranchOptions · class · L99-L99 — internal sealed record BranchOptions(IReadOnlyList<string> Branches, string? PreselectedBranch);
