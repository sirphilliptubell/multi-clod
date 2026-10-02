# src/MultiClod.App/BatchStart/BatchStartPlanningModel.cs

- BatchStartPlanningModel · class · L16-L120 — internal sealed class BatchStartPlanningModel(IGitRepository repository, IGitWorktree worktree)
- RevalidateRow · method · L23-L71 — internal void RevalidateRow(BatchStartRowViewModel row, string defaultDirectory, bool useWorktrees)
- RevalidateAll · method · L73-L82 — internal void RevalidateAll(IEnumerable<BatchStartRowViewModel> rows, string defaultDirectory, bool useWorktrees)
- CountMissingDirectories · method · L91-L92 — internal int CountMissingDirectories(IEnumerable<BatchStartRowViewModel> rows) =>
- GetInvalidFromBranchErrors · method · L94-L95 — internal IReadOnlyList<string> GetInvalidFromBranchErrors(IEnumerable<BatchStartRowViewModel> rows) =>
- GetBranchesForRepo · method · L97-L97 — internal IReadOnlyList<string> GetBranchesForRepo(string repoRoot) => this.GetBranchOptionsCached(repoRoot).Branches;
- GetBranchOptionsCached · method · L99-L108 — private BranchOptions GetBranchOptionsCached(string repoRoot)
- GetLocalBranchesCached · method · L110-L119 — private IReadOnlyList<string> GetLocalBranchesCached(string repoRoot)
