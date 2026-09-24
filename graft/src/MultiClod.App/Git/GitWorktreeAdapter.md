# src/MultiClod.App/Git/GitWorktreeAdapter.cs

- GitWorktreeAdapter · class · L10-L103 — internal sealed class GitWorktreeAdapter : IGitWorktree
- ComputeWorktreePath · method · L18-L23 — public static string ComputeWorktreePath(string repoRoot, string worktreeName)
- TryCreate · method · L35-L61 — public bool TryCreate(string repoRoot, string worktreeName, string baseBranch, out string worktreePath, out string error)
- TryRemove · method · L69-L80 — public bool TryRemove(string repoRoot, string worktreePath, out string error)
- TryCheckoutSubmodules · method · L87-L102 — public bool TryCheckoutSubmodules(string worktreePath, bool recursive, out string error)
