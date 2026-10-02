# src/MultiClod.App/Git/WorktreeRemovalModel.cs

- WorktreeRemovalModel · class · L19-L105 — internal sealed class WorktreeRemovalModel(
- IsWorktreeAsync · method · L24-L25 — public Task<bool> IsWorktreeAsync(string folder, CancellationToken cancellationToken = default) =>
- GetStatusAsync · method · L27-L28 — public Task<WorkingTreeStatus> GetStatusAsync(string folder, IProgress<WorktreeCheckProgress>? progress = null, CancellationToken cancellationToken = default) =>
- CheckAsync · method · L36-L52 — public async Task<WorktreeDeletionCheck?> CheckAsync(
- IsAggregateRepositoryAsync · method · L60-L75 — public async Task<bool> IsAggregateRepositoryAsync(string folder, AggregateRepositorySettings settings, CancellationToken cancellationToken = default)
- IsClean · method · L84-L88 — public bool IsClean(WorkingTreeStatus status, bool isAggregateRepository) =>
- RemoveAsync · method · L95-L104 — public async Task<GitOperationResult> RemoveAsync(string worktreePath, CancellationToken cancellationToken = default)
- WorktreeDeletionCheck · class · L111-L111 — internal readonly record struct WorktreeDeletionCheck(WorkingTreeStatus Status, bool IsAggregateRepository, bool IsClean);
