# src/MultiClod.App/Provisioning/SessionProvisioningService.cs

- ProvisioningOutcome · enum · L11-L16 — public enum ProvisioningOutcome
- SessionProvisioningService · class · L34-L329 — public sealed class SessionProvisioningService(IGitWorktreeAdd worktreeAdd, IGitSubmoduleUpdate submoduleUpdate) : IDisposable
- Start · method · L50-L79 — public void Start(
- StartFromRef · method · L87-L118 — public void StartFromRef(
- StartSubmoduleOnlyRetry · method · L125-L134 — public void StartSubmoduleOnlyRetry(Guid sessionId, string workingDirectory, bool recursive, string logPath)
- Cancel · method · L141-L150 — public void Cancel(Guid sessionId)
- IsProvisioning · method · L152-L158 — public bool IsProvisioning(Guid sessionId)
- Dispose · method · L160-L179 — public void Dispose()
- RegisterJob · method · L181-L197 — private CancellationTokenSource? RegisterJob(Guid sessionId)
- RunPipelineAsync · method · L199-L250 — private async Task RunPipelineAsync(
- RunSubmoduleOnlyAsync · method · L252-L266 — private async Task RunSubmoduleOnlyAsync(Guid sessionId, string workingDirectory, bool recursive, string logPath, CancellationToken cancellationToken)
- RunSubmoduleUpdateAsync · method · L268-L280 — private Task<bool> RunSubmoduleUpdateAsync(string workingDirectory, bool recursive, string logPath, CancellationToken cancellationToken)
- RunLoggedAsync · method · L289-L315 — private async Task<bool> RunLoggedAsync(string logPath, Func<Action<string>, Task> runStep)
- RemoveJob · method · L317-L323 — private void RemoveJob(Guid sessionId)
- Complete · method · L325-L328 — private void Complete(Guid sessionId, ProvisioningOutcome outcome)
