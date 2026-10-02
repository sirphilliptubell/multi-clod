# src/MultiClod.Git/Operations/WorkingTreeStatusProvider.cs

- IWorkingTreeStatusProvider · interface · L6-L15 — public interface IWorkingTreeStatusProvider
- GetStatusAsync · method · L14-L14 — Task<WorkingTreeStatus> GetStatusAsync(string folder, IProgress<WorktreeCheckProgress>? progress, CancellationToken cancellationToken);
- WorkingTreeStatusProvider · class · L17-L92 — internal sealed class WorkingTreeStatusProvider(
- GetStatusAsync · method · L23-L68 — public async Task<WorkingTreeStatus> GetStatusAsync(string folder, IProgress<WorktreeCheckProgress>? progress, CancellationToken cancellationToken)
- HasPendingChangesAsync · method · L70-L77 — private async Task<bool> HasPendingChangesAsync(string folder, bool ignoreSubmodules, CancellationToken cancellationToken)
- IsUnpushedAsync · method · L84-L91 — private async Task<bool> IsUnpushedAsync(string folder, string commit, CancellationToken cancellationToken)
