# src/MultiClod.App/Git/WorktreeSectionModel.cs

- WorktreeSectionModel · class · L14-L82 — internal sealed class WorktreeSectionModel(IGitRepository repository, IGitWorktree worktree)
- TryDetectRepo · method · L16-L16 — public bool TryDetectRepo(string folder, out string repoRoot) => repository.TryGetRepoRoot(folder, out repoRoot);
- GetRepositoryName · method · L24-L24 — public string GetRepositoryName(string repoRoot) => repository.GetRepositoryName(repoRoot);
- GetBranchOptions · method · L33-L69 — public BranchOptions GetBranchOptions(string repoRoot)
- TryCreateWorktree · method · L71-L72 — public bool TryCreateWorktree(string repoRoot, string worktreeName, string baseBranch, string? worktreeRootFolder, out string worktreePath, out string error) =>
- TryCheckoutSubmodules · method · L74-L75 — public bool TryCheckoutSubmodules(string worktreePath, bool recursive, out string error) =>
- RemoteBranchShortName · method · L77-L81 — private static string RemoteBranchShortName(string remoteBranch)
- BranchOptions · class · L84-L84 — internal sealed record BranchOptions(IReadOnlyList<string> Branches, string? PreselectedBranch);
