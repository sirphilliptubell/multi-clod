# src/MultiClod.App/BatchStart/BatchStartPlanningModel.cs

- BatchStartPlanningModel · class · L19-L128 — internal sealed class BatchStartPlanningModel(IRepositoryInspector repository, IWorktreeManager worktrees)
- RevalidateRowAsync · method · L26-L74 — internal async Task RevalidateRowAsync(BatchStartRowViewModel row, string defaultDirectory, bool useWorktrees, CancellationToken cancellationToken = default)
- RevalidateAllAsync · method · L76-L89 — internal async Task RevalidateAllAsync(IEnumerable<BatchStartRowViewModel> rows, string defaultDirectory, bool useWorktrees, CancellationToken cancellationToken = default)
- CountMissingDirectories · method · L98-L99 — internal int CountMissingDirectories(IEnumerable<BatchStartRowViewModel> rows) =>
- GetInvalidFromBranchErrors · method · L101-L102 — internal IReadOnlyList<string> GetInvalidFromBranchErrors(IEnumerable<BatchStartRowViewModel> rows) =>
- GetBranchesForRepoAsync · method · L104-L105 — internal async Task<IReadOnlyList<string>> GetBranchesForRepoAsync(string repoRoot, CancellationToken cancellationToken = default) =>
- GetBranchOptionsCachedAsync · method · L107-L116 — private async Task<BranchOptions> GetBranchOptionsCachedAsync(string repoRoot, CancellationToken cancellationToken)
- GetLocalBranchesCachedAsync · method · L118-L127 — private async Task<IReadOnlyList<string>> GetLocalBranchesCachedAsync(string repoRoot, CancellationToken cancellationToken)
