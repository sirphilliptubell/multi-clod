# src/MultiClod.Git/Operations/WorktreeManager.cs

- IWorktreeManager · interface · L6-L48 — public interface IWorktreeManager
- ComputeWorktreePath · method · L16-L16 — string ComputeWorktreePath(string repoRoot, string worktreeName, string repositoryName, string? worktreeRootFolder);
- CreateAsync · method · L25-L32 — Task<WorktreeCreateResult> CreateAsync(
- RemoveAsync · method · L39-L39 — Task<GitOperationResult> RemoveAsync(string repoRoot, string worktreePath, CancellationToken cancellationToken);
- CheckoutSubmodulesAsync · method · L47-L47 — Task<GitOperationResult> CheckoutSubmodulesAsync(string worktreePath, bool recursive, Action<string>? onOutputLine, CancellationToken cancellationToken);
- WorktreeManager · class · L50-L155 — internal sealed class WorktreeManager(
- ComputeWorktreePath · method · L55-L65 — public string ComputeWorktreePath(string repoRoot, string worktreeName, string repositoryName, string? worktreeRootFolder)
- CreateAsync · method · L67-L107 — public async Task<WorktreeCreateResult> CreateAsync(
- RemoveAsync · method · L109-L121 — public async Task<GitOperationResult> RemoveAsync(string repoRoot, string worktreePath, CancellationToken cancellationToken)
- CheckoutSubmodulesAsync · method · L123-L142 — public async Task<GitOperationResult> CheckoutSubmodulesAsync(string worktreePath, bool recursive, Action<string>? onOutputLine, CancellationToken cancellationToken)
- DescribeFailure · method · L146-L154 — private static string DescribeFailure(GitException ex, string generic)
