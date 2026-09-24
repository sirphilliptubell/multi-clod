# src/MultiClod.App/Git/GitWorktreeAdapter.cs

- GitWorktreeAdapter · class · L10-L111 — internal sealed class GitWorktreeAdapter : IGitWorktree
- ComputeWorktreePath · method · L22-L32 — public static string ComputeWorktreePath(string repoRoot, string worktreeName, string repositoryName, string? worktreeRootFolder)
- TryCreate · method · L43-L69 — public bool TryCreate(string repoRoot, string worktreeName, string baseBranch, string repositoryName, string? worktreeRootFolder, out string worktreePath, out string error)
- TryRemove · method · L77-L88 — public bool TryRemove(string repoRoot, string worktreePath, out string error)
- TryCheckoutSubmodules · method · L95-L110 — public bool TryCheckoutSubmodules(string worktreePath, bool recursive, out string error)
