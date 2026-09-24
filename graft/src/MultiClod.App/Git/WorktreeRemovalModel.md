# src/MultiClod.App/Git/WorktreeRemovalModel.cs

- WorktreeRemovalModel · class · L17-L88 — internal sealed class WorktreeRemovalModel(IGitRepository repository, IGitWorktree worktree)
- IsWorktree · method · L19-L19 — public bool IsWorktree(string folder) => repository.IsLinkedWorktree(folder);
- GetStatus · method · L21-L22 — public WorkingTreeStatus GetStatus(string folder, IProgress<WorktreeCheckProgress>? progress = null, CancellationToken cancellationToken = default) =>
- Check · method · L30-L46 — public WorktreeDeletionCheck? Check(
- IsAggregateRepository · method · L54-L57 — public bool IsAggregateRepository(string folder, AggregateRepositorySettings settings) =>
- IsClean · method · L66-L70 — public bool IsClean(WorkingTreeStatus status, bool isAggregateRepository) =>
- TryRemove · method · L77-L87 — public bool TryRemove(string worktreePath, out string error)
- WorktreeDeletionCheck · class · L94-L94 — internal readonly record struct WorktreeDeletionCheck(WorkingTreeStatus Status, bool IsAggregateRepository, bool IsClean);
