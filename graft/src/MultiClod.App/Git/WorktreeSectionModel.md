# src/MultiClod.App/Git/WorktreeSectionModel.cs

- WorktreeSectionModel · class · L14-L74 — internal sealed class WorktreeSectionModel(IGitRepository repository, IGitWorktree worktree)
- TryDetectRepo · method · L16-L16 — public bool TryDetectRepo(string folder, out string repoRoot) => repository.TryGetRepoRoot(folder, out repoRoot);
- GetBranchOptions · method · L25-L61 — public BranchOptions GetBranchOptions(string repoRoot)
- TryCreateWorktree · method · L63-L64 — public bool TryCreateWorktree(string repoRoot, string worktreeName, string baseBranch, out string worktreePath, out string error) =>
- TryCheckoutSubmodules · method · L66-L67 — public bool TryCheckoutSubmodules(string worktreePath, bool recursive, out string error) =>
- RemoteBranchShortName · method · L69-L73 — private static string RemoteBranchShortName(string remoteBranch)
- BranchOptions · class · L76-L76 — internal sealed record BranchOptions(IReadOnlyList<string> Branches, string? PreselectedBranch);
