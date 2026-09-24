# src/MultiClod.App/Git/IGitWorktree.cs

- IGitWorktree · interface · L8-L20 — internal interface IGitWorktree
- TryCreate · method · L10-L10 — bool TryCreate(string repoRoot, string worktreeName, string baseBranch, string repositoryName, string? worktreeRootFolder, out string worktreePath, out string error);
- TryRemove · method · L12-L12 — bool TryRemove(string repoRoot, string worktreePath, out string error);
- TryCheckoutSubmodules · method · L19-L19 — bool TryCheckoutSubmodules(string worktreePath, bool recursive, out string error);
